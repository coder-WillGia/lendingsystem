using System;
using System.Linq;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Persistence.Seed
{
    public static class DatabaseSeeder
    {
        // Fixed GUIDs so they are idempotent (won't duplicate on every restart)
        private static readonly Guid AdminRoleId     = Guid.Parse("11111111-1111-1111-1111-111111111111");
        private static readonly Guid CollectorRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        private static readonly Guid AdminUserId     = Guid.Parse("33333333-3333-3333-3333-333333333333");

        // System tenant used exclusively for the platform admin (not a real business company)
        private static readonly Guid SystemTenantId  = Guid.Parse("00000000-0000-0000-0000-000000000001");

        public static void Seed(ApplicationDbContext context)
        {
            SeedSystemTenant(context);
            SeedRoles(context);
            SeedPermissions(context);
            SeedAdminUser(context);
            SeedRolePermissions(context);
            SeedUserRole(context);
        }

        // ─── System Tenant ────────────────────────────────────────────────────────
        private static void SeedSystemTenant(ApplicationDbContext context)
        {
            if (context.Tenants.IgnoreQueryFilters().Any(t => t.Id == SystemTenantId))
                return;

            context.Tenants.Add(new Tenant(
                SystemTenantId,
                "System",
                "LendingSystem Platform",
                "00000000000"
            ));
            context.SaveChanges();
        }

        // ─── Roles ────────────────────────────────────────────────────────────────
        private static void SeedRoles(ApplicationDbContext context)
        {
            if (!context.Roles.Any(r => r.Id == AdminRoleId))
            {
                context.Roles.Add(new Role(AdminRoleId, "Admin", "System Administrator - Full access to the platform"));
                context.SaveChanges();
            }

            if (!context.Roles.Any(r => r.Id == CollectorRoleId))
            {
                context.Roles.Add(new Role(CollectorRoleId, "Collector", "Field Money Collector - Mobile app access"));
                context.SaveChanges();
            }
        }

        // ─── Permissions ──────────────────────────────────────────────────────────
        private static void SeedPermissions(ApplicationDbContext context)
        {
            var permissions = new[]
            {
                (Guid.Parse("44444444-4444-4444-4444-000000000001"), "users.manage",            "Manage platform users"),
                (Guid.Parse("44444444-4444-4444-4444-000000000002"), "collectors.manage",       "Manage field collectors"),
                (Guid.Parse("44444444-4444-4444-4444-000000000003"), "customers.read",          "View customer profiles"),
                (Guid.Parse("44444444-4444-4444-4444-000000000004"), "customers.create",        "Create new customers"),
                (Guid.Parse("44444444-4444-4444-4444-000000000005"), "customers.update",        "Update customer profiles"),
                (Guid.Parse("44444444-4444-4444-4444-000000000006"), "loans.read",              "View all loans"),
                (Guid.Parse("44444444-4444-4444-4444-000000000007"), "loans.read.own",          "View own assigned loans"),
                (Guid.Parse("44444444-4444-4444-4444-000000000008"), "loans.create",            "Request a loan for a customer"),
                (Guid.Parse("44444444-4444-4444-4444-000000000009"), "payments.read",           "View all payment history"),
                (Guid.Parse("44444444-4444-4444-4444-000000000010"), "payments.read.own",       "View own recorded payments"),
                (Guid.Parse("44444444-4444-4444-4444-000000000011"), "payments.create",         "Record payment for loan installments"),
                (Guid.Parse("44444444-4444-4444-4444-000000000012"), "expenses.read",           "View all route expenses"),
                (Guid.Parse("44444444-4444-4444-4444-000000000013"), "expenses.read.own",       "View own route expenses"),
                (Guid.Parse("44444444-4444-4444-4444-000000000014"), "expenses.create",         "Register fuel/route expenses"),
                (Guid.Parse("44444444-4444-4444-4444-000000000015"), "expenses.approve",        "Approve or reject collector expenses"),
                (Guid.Parse("44444444-4444-4444-4444-000000000016"), "cash_movements.read",     "View cash register audits"),
                (Guid.Parse("44444444-4444-4444-4444-000000000017"), "cash_movements.read.own", "View own cash balances"),
                (Guid.Parse("44444444-4444-4444-4444-000000000018"), "cash_movements.create",   "Log manual box movements"),
                (Guid.Parse("44444444-4444-4444-4444-000000000019"), "reports.read",            "Access financial analytics reports"),
            };

            foreach (var (id, code, description) in permissions)
            {
                if (!context.Permissions.Any(p => p.Id == id))
                {
                    context.Permissions.Add(new Permission(id, code, description));
                }
            }
            context.SaveChanges();
        }

        // ─── Admin User ───────────────────────────────────────────────────────────
        private static void SeedAdminUser(ApplicationDbContext context)
        {
            if (context.Users.IgnoreQueryFilters().Any(u => u.Id == AdminUserId))
                return;

            // Password: Admin123! — hashed with PBKDF2/SHA256 (replace with a real hash before going live)
            const string passwordHash = "AQAAAAIAAYagAAAAEK5t0KuLPLJCo6LsP8mqFVFcPJ5LCxO2qXZPDpxFWxHtl2nQXd0fjDcjXiFV3GUd3A==";

            context.Users.Add(new User(
                AdminUserId,
                SystemTenantId,
                "Platform Administrator",
                "admin@lending.com",
                passwordHash
            ));
            context.SaveChanges();
        }

        // ─── Role → Permission assignments ────────────────────────────────────────
        private static void SeedRolePermissions(ApplicationDbContext context)
        {
            // Admin gets all permissions
            var adminPermissionNumbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19 };
            foreach (var num in adminPermissionNumbers)
            {
                var permId = Guid.Parse($"44444444-4444-4444-4444-0000000000{num:D2}");
                if (!context.RolePermissions.Any(rp => rp.RoleId == AdminRoleId && rp.PermissionId == permId))
                {
                    context.RolePermissions.Add(new RolePermission(AdminRoleId, permId));
                }
            }

            // Collector gets field-level permissions only
            var collectorPermissionNumbers = new[] { 3, 4, 7, 8, 10, 11, 13, 14, 17, 18 };
            foreach (var num in collectorPermissionNumbers)
            {
                var permId = Guid.Parse($"44444444-4444-4444-4444-0000000000{num:D2}");
                if (!context.RolePermissions.Any(rp => rp.RoleId == CollectorRoleId && rp.PermissionId == permId))
                {
                    context.RolePermissions.Add(new RolePermission(CollectorRoleId, permId));
                }
            }
            context.SaveChanges();
        }

        // ─── User → Role assignment ───────────────────────────────────────────────
        private static void SeedUserRole(ApplicationDbContext context)
        {
            if (!context.UserRoles.IgnoreQueryFilters().Any(ur => ur.UserId == AdminUserId && ur.RoleId == AdminRoleId))
            {
                context.UserRoles.Add(new UserRole(AdminUserId, AdminRoleId));
                context.SaveChanges();
            }
        }
    }
}
