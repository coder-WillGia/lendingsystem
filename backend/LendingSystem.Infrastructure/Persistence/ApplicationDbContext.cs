using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.AppVersions.Domain.Entities;
using LendingSystem.Core.Modules.Loans.Domain.Entities;
using LendingSystem.Core.Modules.Payments.Domain.Entities;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.CashMovements.Domain.Entities;
using LendingSystem.Core.Modules.Expenses.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IUnitOfWork
    {
        private readonly ITenantProvider _tenantProvider;
        private Guid? CurrentTenantId => _tenantProvider.GetTenantId();

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Loan> Loans => Set<Loan>();
        public DbSet<Installment> Installments => Set<Installment>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Collector> Collectors => Set<Collector>();
        public DbSet<CashMovement> CashMovements => Set<CashMovement>();
        public DbSet<Expense> Expenses => Set<Expense>();
        
        // RBAC tables
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<RoleAssignment> RoleAssignments => Set<RoleAssignment>();
        
        // Tenants table
        public DbSet<Tenant> Tenants => Set<Tenant>();

        // RbacRoutes table
        public DbSet<RbacRoute> RbacRoutes => Set<RbacRoute>();

        // UserSessions table
        public DbSet<UserSession> UserSessions => Set<UserSession>();

        // CollectorAppCredentials table
        public DbSet<CollectorAppCredential> CollectorAppCredentials => Set<CollectorAppCredential>();

        // AppVersions table
        public DbSet<AppVersion> AppVersions => Set<AppVersion>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantProvider tenantProvider)
            : base(options)
        {
            _tenantProvider = tenantProvider;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Multitenancy + Soft Delete Global Query Filters
            modelBuilder.Entity<User>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<Customer>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<Loan>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<Payment>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<Collector>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<CashMovement>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<Expense>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<CollectorAppCredential>().HasQueryFilter(e => CurrentTenantId == null || e.TenantId == CurrentTenantId);
            
            // Installment does not support soft-delete directly (it is cascaded in database or modified via status)
            modelBuilder.Entity<Installment>().HasQueryFilter(e => CurrentTenantId == null || e.TenantId == CurrentTenantId);
            modelBuilder.Entity<UserRole>().HasQueryFilter(e => (CurrentTenantId == null || e.User.TenantId == CurrentTenantId) && !e.User.IsDeleted);

            // Global mapping loop for BaseEntity properties (Id, CreatedAt, UpdatedAt)
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property("Id")
                        .HasColumnName("id");
                    
                    modelBuilder.Entity(entityType.ClrType)
                        .Property("CreatedAt")
                        .HasColumnName("created_at");

                    modelBuilder.Entity(entityType.ClrType)
                        .Property("UpdatedAt")
                        .HasColumnName("updated_at");
                }

                // Global mapping loop for ISoftDelete columns (is_deleted, deleted_at)
                if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(ISoftDelete.IsDeleted))
                        .HasColumnName("is_deleted");

                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(ISoftDelete.DeletedAt))
                        .HasColumnName("deleted_at");
                }
            }

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // Loan mapping
            modelBuilder.Entity<Loan>(entity =>
            {
                entity.ToTable("loans");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.CustomerId).HasColumnName("customer_id");
                entity.Property(e => e.CreatedByCollectorId).HasColumnName("collector_id");
                entity.Property(e => e.InterestRate).HasColumnName("interest_rate").HasPrecision(5, 4);
                entity.Property(e => e.TermInDays).HasColumnName("term_in_days");
                entity.Property(e => e.Status).HasColumnName("status").HasConversion<string>();
                entity.Property(e => e.StartDate).HasColumnName("start_date");
                entity.Property(e => e.DueDate).HasColumnName("due_date");

                entity.OwnsOne(e => e.PrincipalAmount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("principal_amount").HasPrecision(18, 2);
                });

                entity.OwnsOne(e => e.TotalDue, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("total_due").HasPrecision(18, 2);
                });

                entity.OwnsOne(e => e.OutstandingBalance, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("outstanding_balance").HasPrecision(18, 2);
                });

                entity.HasOne(e => e.Customer)
                    .WithMany()
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.Installments)
                    .WithOne()
                    .HasForeignKey(c => c.LoanId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Payments)
                    .WithOne()
                    .HasForeignKey(p => p.LoanId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Installment mapping
            modelBuilder.Entity<Installment>(entity =>
            {
                entity.ToTable("installments");
                entity.Property(e => e.LoanId).HasColumnName("loan_id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.InstallmentNumber).HasColumnName("installment_number");
                entity.Property(e => e.DueDate).HasColumnName("due_date");
                entity.Property(e => e.PaidAt).HasColumnName("paid_at");
                entity.Property(e => e.Status).HasColumnName("status").HasConversion<string>();

                entity.OwnsOne(e => e.Amount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
                });

                entity.OwnsOne(e => e.AmountPaid, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount_paid").HasPrecision(18, 2);
                });
            });

            // Payment mapping
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("payments");
                entity.Property(e => e.LoanId).HasColumnName("loan_id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.CollectorId).HasColumnName("collector_id");
                entity.Property(e => e.PaidAt).HasColumnName("paid_at");
                entity.Property(e => e.CollectionAddress).HasColumnName("collection_address").HasMaxLength(300);
                entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500);

                entity.OwnsOne(e => e.AmountPaid, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount_paid").HasPrecision(18, 2);
                });

                entity.OwnsOne(e => e.Location, loc =>
                {
                    loc.Property(l => l.Latitude).HasColumnName("latitude");
                    loc.Property(l => l.Longitude).HasColumnName("longitude");
                });
            });

            // CashMovement mapping
            modelBuilder.Entity<CashMovement>(entity =>
            {
                entity.ToTable("cash_movements");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.CollectorId).HasColumnName("collector_id");
                entity.Property(e => e.Timestamp).HasColumnName("timestamp");
                entity.Property(e => e.Type).HasColumnName("type").HasConversion<string>();
                entity.Property(e => e.Description).IsRequired().HasColumnName("description").HasMaxLength(200);
                entity.Property(e => e.AuthorizedById).HasColumnName("authorized_by_id");

                entity.OwnsOne(e => e.Amount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
                });
            });

            // Expense mapping
            modelBuilder.Entity<Expense>(entity =>
            {
                entity.ToTable("expenses");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.CollectorId).HasColumnName("collector_id");
                entity.Property(e => e.ExpenseDate).HasColumnName("expense_date");
                entity.Property(e => e.ExpenseCategoryId).HasColumnName("expense_category_id");
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(300);
                entity.Property(e => e.ReceiptPhotoUrl).HasColumnName("receipt_photo_url").HasMaxLength(500);
                entity.Property(e => e.ExpenseAddress).HasColumnName("expense_address").HasMaxLength(300);
                entity.Property(e => e.Status).HasColumnName("status").HasConversion<string>();
                entity.Property(e => e.AdminComment).HasColumnName("admin_comment").HasMaxLength(500);
                entity.Property(e => e.ApprovedById).HasColumnName("approved_by_id");
                entity.Property(e => e.ApprovedAt).HasColumnName("approved_at");

                entity.OwnsOne(e => e.Amount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
                });

                entity.OwnsOne(e => e.Location, loc =>
                {
                    loc.Property(l => l.Latitude).HasColumnName("latitude");
                    loc.Property(l => l.Longitude).HasColumnName("longitude");
                });
            });

        }

        private Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? _currentTransaction;

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null) return;
            _currentTransaction = await Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await SaveChangesAsync(cancellationToken);
                if (_currentTransaction != null)
                {
                    await _currentTransaction.CommitAsync(cancellationToken);
                }
            }
            catch
            {
                await RollbackTransactionAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    _currentTransaction.Dispose();
                    _currentTransaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.RollbackAsync(cancellationToken);
                }
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    _currentTransaction.Dispose();
                    _currentTransaction = null;
                }
            }
        }
    }
}
