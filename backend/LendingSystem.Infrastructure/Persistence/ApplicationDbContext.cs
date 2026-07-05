using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Clients.Domain.Entities;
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

            // Tenant table mapping
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.ToTable("tenants");
                entity.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(150);
                entity.Property(e => e.BusinessName).HasColumnName("business_name").HasMaxLength(150);
                entity.Property(e => e.Ruc).IsRequired().HasColumnName("ruc").HasMaxLength(20);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            // Customer mapping
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("customers");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(200);
                entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
                entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(300);
                entity.Property(e => e.BusinessName).HasColumnName("business_name").HasMaxLength(150);
                entity.Property(e => e.NationalId).IsRequired().HasColumnName("national_id").HasMaxLength(20);
                entity.Property(e => e.IsActive).HasColumnName("is_active");

                // Composite unique index to avoid duplication inside same tenant
                entity.HasIndex(e => new { e.TenantId, e.NationalId }).IsUnique();

                entity.OwnsOne(e => e.Location, loc =>
                {
                    loc.Property(l => l.Latitude).HasColumnName("latitude");
                    loc.Property(l => l.Longitude).HasColumnName("longitude");
                });
            });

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

            // Collector mapping
            modelBuilder.Entity<Collector>(entity =>
            {
                entity.ToTable("collectors");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
                entity.Property(e => e.IsActive).HasColumnName("is_active");

                entity.HasOne(e => e.User)
                    .WithOne()
                    .HasForeignKey<Collector>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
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

            // RBAC Tables Mapping
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.FullName).IsRequired().HasColumnName("full_name").HasMaxLength(150);
                entity.Property(e => e.Email).IsRequired().HasColumnName("email").HasMaxLength(150);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.PasswordHash).IsRequired().HasColumnName("password_hash");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("rbac_roles");
                entity.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(50);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(250);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.ToTable("rbac_permissions");
                entity.Property(e => e.Code).IsRequired().HasColumnName("code").HasMaxLength(50);
                entity.HasIndex(e => e.Code).IsUnique();
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(250);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<RoleAssignment>(entity =>
            {
                entity.ToTable("rbac_role_assignments");
                entity.HasKey(e => new { e.SourceRoleId, e.TargetRoleId });
                entity.Property(e => e.SourceRoleId).HasColumnName("source_role_id");
                entity.Property(e => e.TargetRoleId).HasColumnName("target_role_id");

                entity.HasOne(e => e.SourceRole)
                    .WithMany()
                    .HasForeignKey(e => e.SourceRoleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.TargetRole)
                    .WithMany()
                    .HasForeignKey(e => e.TargetRoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.ToTable("rbac_role_permissions");
                entity.HasKey(e => new { e.RoleId, e.PermissionId });
                entity.Property(e => e.RoleId).HasColumnName("role_id");
                entity.Property(e => e.PermissionId).HasColumnName("permission_id");

                entity.HasOne(e => e.Role)
                    .WithMany(r => r.RolePermissions)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Permission)
                    .WithMany()
                    .HasForeignKey(e => e.PermissionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("rbac_user_roles");
                entity.HasKey(e => new { e.UserId, e.RoleId });
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.RoleId).HasColumnName("role_id");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Role)
                    .WithMany()
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RbacRoute>(entity =>
            {
                entity.ToTable("rbac_routes");
                entity.Property(e => e.Path).IsRequired().HasColumnName("path").HasMaxLength(250);
                entity.HasIndex(e => e.Path).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(100);
                entity.Property(e => e.IsLanding).HasColumnName("is_landing");
                entity.Property(e => e.PermissionId).HasColumnName("permission_id");

                entity.HasOne(e => e.Permission)
                    .WithMany()
                    .HasForeignKey(e => e.PermissionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserSession>(entity =>
            {
                entity.ToTable("user_sessions");
                entity.Property(e => e.UserId).IsRequired().HasColumnName("user_id");
                entity.Property(e => e.SessionId).IsRequired().HasColumnName("session_id");
                entity.HasIndex(e => e.SessionId).IsUnique();
                entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
                entity.Property(e => e.ExpiresAt).IsRequired().HasColumnName("expires_at");
                entity.Property(e => e.RevokedAt).HasColumnName("revoked_at");
                entity.Property(e => e.IsActive).IsRequired().HasColumnName("is_active");
                entity.Property(e => e.DeviceId).HasColumnName("device_id");
                entity.Property(e => e.DeviceName).HasColumnName("device_name");
                entity.Property(e => e.IpAddress).HasColumnName("ip_address");
                entity.Property(e => e.UserAgent).HasColumnName("user_agent");
                entity.Property(e => e.LastActivityAt).HasColumnName("last_activity_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed data is managed in Infrastructure/Persistence/Seed/DatabaseSeeder.cs
            // It is executed at application startup via Program.cs (EnsureCreated + DatabaseSeeder.Seed)
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}