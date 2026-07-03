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
using LendingSystem.Core.Modules.Shared.Domain.Repositories;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IUnitOfWork
    {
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

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Customer mapping
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("customers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(200);
                entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
                entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(300);
                entity.Property(e => e.BusinessName).HasColumnName("business_name").HasMaxLength(150);
                entity.Property(e => e.NationalId).IsRequired().HasColumnName("national_id").HasMaxLength(20);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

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
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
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
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.LoanId).HasColumnName("loan_id");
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
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.LoanId).HasColumnName("loan_id");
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
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.HasOne(e => e.User)
                    .WithOne()
                    .HasForeignKey<Collector>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // CashMovement mapping
            modelBuilder.Entity<CashMovement>(entity =>
            {
                entity.ToTable("cash_movements");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.CollectorId).HasColumnName("collector_id");
                entity.Property(e => e.Timestamp).HasColumnName("timestamp");
                entity.Property(e => e.Type).HasColumnName("type").HasConversion<string>();
                entity.Property(e => e.Description).IsRequired().HasColumnName("description").HasMaxLength(200);
                entity.Property(e => e.AuthorizedById).HasColumnName("authorized_by_id");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.OwnsOne(e => e.Amount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
                });
            });

            // Expense mapping
            modelBuilder.Entity<Expense>(entity =>
            {
                entity.ToTable("expenses");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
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
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FullName).IsRequired().HasColumnName("full_name").HasMaxLength(150);
                entity.Property(e => e.Email).IsRequired().HasColumnName("email").HasMaxLength(150);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.PasswordHash).IsRequired().HasColumnName("password_hash");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("rbac_roles");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(50);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(250);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.ToTable("rbac_permissions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Code).IsRequired().HasColumnName("code").HasMaxLength(50);
                entity.HasIndex(e => e.Code).IsUnique();
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(250);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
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

            // DATABASE SEEDING
            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var adminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var collectorRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

            modelBuilder.Entity<Role>().HasData(
                new { Id = adminRoleId, Name = "Admin", Description = "System Administrator", IsActive = true, CreatedAt = seedDate },
                new { Id = collectorRoleId, Name = "Collector", Description = "Field Money Collector", IsActive = true, CreatedAt = seedDate }
            );

            // Permisos
            var permissionsList = new[] {
                new { Code = "users.manage", Desc = "Manage platform users", Id = Guid.Parse("44444444-4444-4444-4444-000000000001") },
                new { Code = "collectors.manage", Desc = "Manage field collectors", Id = Guid.Parse("44444444-4444-4444-4444-000000000002") },
                new { Code = "customers.read", Desc = "View customer profiles", Id = Guid.Parse("44444444-4444-4444-4444-000000000003") },
                new { Code = "customers.create", Desc = "Create new customers", Id = Guid.Parse("44444444-4444-4444-4444-000000000004") },
                new { Code = "customers.update", Desc = "Update customer profiles", Id = Guid.Parse("44444444-4444-4444-4444-000000000005") },
                new { Code = "loans.read", Desc = "View all loans", Id = Guid.Parse("44444444-4444-4444-4444-000000000006") },
                new { Code = "loans.read.own", Desc = "View own assigned loans", Id = Guid.Parse("44444444-4444-4444-4444-000000000007") },
                new { Code = "loans.create", Desc = "Request a loan for a customer", Id = Guid.Parse("44444444-4444-4444-4444-000000000008") },
                new { Code = "payments.read", Desc = "View all payment history", Id = Guid.Parse("44444444-4444-4444-4444-000000000009") },
                new { Code = "payments.read.own", Desc = "View own recorded payments", Id = Guid.Parse("44444444-4444-4444-4444-000000000010") },
                new { Code = "payments.create", Desc = "Record payment for loan installments", Id = Guid.Parse("44444444-4444-4444-4444-000000000011") },
                new { Code = "expenses.read", Desc = "View all route expenses", Id = Guid.Parse("44444444-4444-4444-4444-000000000012") },
                new { Code = "expenses.read.own", Desc = "View own route expenses", Id = Guid.Parse("44444444-4444-4444-4444-000000000013") },
                new { Code = "expenses.create", Desc = "Register fuel/route expenses", Id = Guid.Parse("44444444-4444-4444-4444-000000000014") },
                new { Code = "expenses.approve", Desc = "Approve/Reject collector expenses", Id = Guid.Parse("44444444-4444-4444-4444-000000000015") },
                new { Code = "cash_movements.read", Desc = "View cash register audits", Id = Guid.Parse("44444444-4444-4444-4444-000000000016") },
                new { Code = "cash_movements.read.own", Desc = "View own cash balances", Id = Guid.Parse("44444444-4444-4444-4444-000000000017") },
                new { Code = "cash_movements.create", Desc = "Log manual box movements", Id = Guid.Parse("44444444-4444-4444-4444-000000000018") },
                new { Code = "reports.read", Desc = "Access financial analytics reports", Id = Guid.Parse("44444444-4444-4444-4444-000000000019") }
            };

            foreach (var perm in permissionsList)
            {
                modelBuilder.Entity<Permission>().HasData(
                    new { Id = perm.Id, Code = perm.Code, Description = perm.Desc, IsActive = true, CreatedAt = seedDate }
                );
            }

            // Bind Admin Permissions
            var adminPermissions = new[] { 1, 2, 3, 4, 5, 6, 8, 9, 12, 15, 16, 19 };
            foreach (var num in adminPermissions)
            {
                modelBuilder.Entity<RolePermission>().HasData(
                    new { RoleId = adminRoleId, PermissionId = Guid.Parse($"44444444-4444-4444-4444-0000000000{num:D2}") }
                );
            }

            // Bind Collector Permissions
            var collectorPermissions = new[] { 3, 4, 7, 8, 10, 11, 13, 14, 17, 18 };
            foreach (var num in collectorPermissions)
            {
                modelBuilder.Entity<RolePermission>().HasData(
                    new { RoleId = collectorRoleId, PermissionId = Guid.Parse($"44444444-4444-4444-4444-0000000000{num:D2}") }
                );
            }

            // Default Admin User Seed (Password is 'Admin123!' hashed using standard PBKDF2 or simulated bcrypt)
            var adminUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
            modelBuilder.Entity<User>().HasData(
                new { 
                    Id = adminUserId, 
                    FullName = "System Administrator", 
                    Email = "admin@lending.com", 
                    PasswordHash = "AQAAAAEAACcQAAAAEGl4t5+N8uF5W7xXvU6fIe4S42v7lF9X/8L8t2rQ8X1z==", // Dummy/Demo hash
                    IsActive = true, 
                    CreatedAt = seedDate 
                }
            );

            modelBuilder.Entity<UserRole>().HasData(
                new { UserId = adminUserId, RoleId = adminRoleId }
            );
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}