using System;
using System.Collections.Generic;
using System.Linq;
using LendingSystem.Core.Modules.Auth.Domain.Entities;
using LendingSystem.Infrastructure.Modules.Auth.Infrastructure.Jwt;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Persistence.Seed
{
    public static class DatabaseSeeder
    {
        // ─── System entity IDs (fixed, idempotent, real UUIDs) ───────────────────
        private static readonly Guid SuperAdminRoleId = Guid.Parse("e3b7fdbc-c419-4a15-95a6-8527d65a9210");
        private static readonly Guid AdminRoleId      = Guid.Parse("5f09a412-85f9-4729-aad1-c374c159cdf7");
        private static readonly Guid CollectorRoleId  = Guid.Parse("f0f1d0f1-08a5-41f0-af9d-3035311ca6a3");
        private static readonly Guid SuperAdminUserId = Guid.Parse("60d666ba-d4a4-4dd7-8ac4-f313fcbc8466");

        // ─── Permission IDs (fixed, idempotent, real UUIDs) ──────────────────────
        private static readonly Guid PermUsersManage          = Guid.Parse("ef8cada2-ac01-4395-9c69-5feeb19c7c75");
        private static readonly Guid PermCollectorsManage     = Guid.Parse("0ad8c14c-2544-43f7-98f8-4c1033b97020");
        private static readonly Guid PermCustomersRead        = Guid.Parse("225159cf-0d85-49fe-8ad3-22a3d2f664cd");
        private static readonly Guid PermCustomersCreate      = Guid.Parse("e1737220-2218-4cad-a84d-e900130a8d57");
        private static readonly Guid PermCustomersUpdate      = Guid.Parse("ef230a45-87b8-4e16-8fe2-d8505c8f96a0");
        private static readonly Guid PermLoansRead            = Guid.Parse("c28ad005-3360-4f59-b3d6-89e83d35a360");
        private static readonly Guid PermLoansReadOwn         = Guid.Parse("fd916aec-5c07-4027-a8dd-987b43136bf7");
        private static readonly Guid PermLoansCreate          = Guid.Parse("bd975ccb-87f0-4124-a091-e1e014f0bb0d");
        private static readonly Guid PermPaymentsRead         = Guid.Parse("b1efc574-418b-4947-b2fa-62f0bb2d7e33");
        private static readonly Guid PermPaymentsReadOwn      = Guid.Parse("7377c587-b0c1-4a29-8760-aeb74aa95136");
        private static readonly Guid PermPaymentsCreate       = Guid.Parse("504d9303-d830-49f3-938a-fb1803ab7172");
        private static readonly Guid PermExpensesRead         = Guid.Parse("015ddaa9-99f4-4198-bd5d-239265925077");
        private static readonly Guid PermExpensesReadOwn      = Guid.Parse("4e1428de-40ba-4566-8154-42f9d3a73c0a");
        private static readonly Guid PermExpensesCreate       = Guid.Parse("da038e79-7d90-47b3-af01-d161779e501b");
        private static readonly Guid PermExpensesApprove      = Guid.Parse("18169a58-838c-4bb5-aff1-6113173a2d8c");
        private static readonly Guid PermCashMovementsRead    = Guid.Parse("0cda5131-8f3f-4de1-810f-ffdba0f0db03");
        private static readonly Guid PermCashMovementsReadOwn = Guid.Parse("cade92b9-3915-4088-813f-4bae1fe3ad5d");
        private static readonly Guid PermCashMovementsCreate  = Guid.Parse("3aea11bf-c5f7-4eb2-9c16-5ab390fa5dc8");
        private static readonly Guid PermReportsRead          = Guid.Parse("3f0059bb-b43e-4b7d-93fe-5e35a7998b20");

        // ─── Permission catalog ───────────────────────────────────────────────────
        private static readonly (Guid Id, string Code, string Description)[] AllPermissions =
        [
            (PermUsersManage,          "users.manage",            "Manage platform users"),
            (PermCollectorsManage,     "collectors.manage",       "Manage field collectors"),
            (PermCustomersRead,        "customers.read",          "View customer profiles"),
            (PermCustomersCreate,      "customers.create",        "Create new customers"),
            (PermCustomersUpdate,      "customers.update",        "Update customer profiles"),
            (PermLoansRead,            "loans.read",              "View all loans"),
            (PermLoansReadOwn,         "loans.read.own",          "View own assigned loans"),
            (PermLoansCreate,          "loans.create",            "Request a loan for a customer"),
            (PermPaymentsRead,         "payments.read",           "View all payment history"),
            (PermPaymentsReadOwn,      "payments.read.own",       "View own recorded payments"),
            (PermPaymentsCreate,       "payments.create",         "Record payment for loan installments"),
            (PermExpensesRead,         "expenses.read",           "View all route expenses"),
            (PermExpensesReadOwn,      "expenses.read.own",       "View own route expenses"),
            (PermExpensesCreate,       "expenses.create",         "Register fuel/route expenses"),
            (PermExpensesApprove,      "expenses.approve",        "Approve or reject collector expenses"),
            (PermCashMovementsRead,    "cash_movements.read",     "View cash register audits"),
            (PermCashMovementsReadOwn, "cash_movements.read.own", "View own cash balances"),
            (PermCashMovementsCreate,  "cash_movements.create",   "Log manual box movements"),
            (PermReportsRead,          "reports.read",            "Access financial analytics reports"),
        ];

        // ─── Role → Permission assignments ───────────────────────────────────────
        private static readonly (Guid RoleId, Guid PermissionId)[] AllRolePermissions =
        [
            // SuperAdmin — full platform access to absolutely everything
            (SuperAdminRoleId, PermUsersManage),
            (SuperAdminRoleId, PermCollectorsManage),
            (SuperAdminRoleId, PermCustomersRead),
            (SuperAdminRoleId, PermCustomersCreate),
            (SuperAdminRoleId, PermCustomersUpdate),
            (SuperAdminRoleId, PermLoansRead),
            (SuperAdminRoleId, PermLoansReadOwn),
            (SuperAdminRoleId, PermLoansCreate),
            (SuperAdminRoleId, PermPaymentsRead),
            (SuperAdminRoleId, PermPaymentsReadOwn),
            (SuperAdminRoleId, PermPaymentsCreate),
            (SuperAdminRoleId, PermExpensesRead),
            (SuperAdminRoleId, PermExpensesReadOwn),
            (SuperAdminRoleId, PermExpensesCreate),
            (SuperAdminRoleId, PermExpensesApprove),
            (SuperAdminRoleId, PermCashMovementsRead),
            (SuperAdminRoleId, PermCashMovementsReadOwn),
            (SuperAdminRoleId, PermCashMovementsCreate),
            (SuperAdminRoleId, PermReportsRead),

            // Admin — full access within their specific Tenant
            (AdminRoleId, PermUsersManage),
            (AdminRoleId, PermCollectorsManage),
            (AdminRoleId, PermCustomersRead),
            (AdminRoleId, PermCustomersCreate),
            (AdminRoleId, PermCustomersUpdate),
            (AdminRoleId, PermLoansRead),
            (AdminRoleId, PermLoansReadOwn),
            (AdminRoleId, PermLoansCreate),
            (AdminRoleId, PermPaymentsRead),
            (AdminRoleId, PermPaymentsReadOwn),
            (AdminRoleId, PermPaymentsCreate),
            (AdminRoleId, PermExpensesRead),
            (AdminRoleId, PermExpensesReadOwn),
            (AdminRoleId, PermExpensesCreate),
            (AdminRoleId, PermExpensesApprove),
            (AdminRoleId, PermCashMovementsRead),
            (AdminRoleId, PermCashMovementsReadOwn),
            (AdminRoleId, PermCashMovementsCreate),
            (AdminRoleId, PermReportsRead),

            // Collector — field-level access only
            (CollectorRoleId, PermCustomersRead),
            (CollectorRoleId, PermCustomersCreate),
            (CollectorRoleId, PermLoansReadOwn),
            (CollectorRoleId, PermLoansCreate),
            (CollectorRoleId, PermPaymentsReadOwn),
            (CollectorRoleId, PermPaymentsCreate),
            (CollectorRoleId, PermExpensesReadOwn),
            (CollectorRoleId, PermExpensesCreate),
            (CollectorRoleId, PermCashMovementsReadOwn),
            (CollectorRoleId, PermCashMovementsCreate),
        ];

        // ─── Entry point ──────────────────────────────────────────────────────────
        public static void Seed(ApplicationDbContext context)
        {
            SeedRoles(context);
            SeedPermissions(context);
            SeedSuperAdminUser(context);
            SeedRolePermissions(context);
            SeedUserRole(context);

            // Single SaveChanges for all pending changes above
            context.SaveChanges();
        }

        // ─── Roles ────────────────────────────────────────────────────────────────
        private static void SeedRoles(ApplicationDbContext context)
        {
            var existingIds = context.Roles
                .Select(r => r.Id)
                .ToHashSet();

            var missing = new List<Role>();
            if (!existingIds.Contains(SuperAdminRoleId))
                missing.Add(new Role(SuperAdminRoleId, "SuperAdmin", "Platform Owner - Unlimited global access"));
            if (!existingIds.Contains(AdminRoleId))
                missing.Add(new Role(AdminRoleId, "Admin", "Tenant Business Administrator - Full access to tenant data"));
            if (!existingIds.Contains(CollectorRoleId))
                missing.Add(new Role(CollectorRoleId, "Collector", "Field Money Collector - Mobile app access"));

            context.Roles.AddRange(missing);
        }

        // ─── Permissions ──────────────────────────────────────────────────────────
        private static void SeedPermissions(ApplicationDbContext context)
        {
            var existingIds = context.Permissions
                .Select(p => p.Id)
                .ToHashSet();

            var missing = AllPermissions
                .Where(p => !existingIds.Contains(p.Id))
                .Select(p => new Permission(p.Id, p.Code, p.Description));

            context.Permissions.AddRange(missing);
        }

        // ─── Super Admin User (tenantId = null) ───────────────────────────────────
        private static void SeedSuperAdminUser(ApplicationDbContext context)
        {
            var existingIds = context.Users
                .IgnoreQueryFilters()
                .Select(u => u.Id)
                .ToHashSet();

            if (!existingIds.Contains(SuperAdminUserId))
            {
                // Hash password dynamically using the new Argon2id hasher
                var hasher = new Argon2PasswordHasherService();
                var passwordHash = hasher.Hash("Admin123!");

                context.Users.Add(new User(
                    SuperAdminUserId,
                    null, // SuperAdmin does NOT belong to any tenant
                    "Super Administrator",
                    "superadmin@lending.com",
                    passwordHash
                ));
            }
        }

        // ─── Role → Permission assignments ────────────────────────────────────────
        private static void SeedRolePermissions(ApplicationDbContext context)
        {
            var existingPairs = context.RolePermissions
                .Select(rp => new ValueTuple<Guid, Guid>(rp.RoleId, rp.PermissionId))
                .ToHashSet();

            var missing = AllRolePermissions
                .Where(rp => !existingPairs.Contains((rp.RoleId, rp.PermissionId)))
                .Select(rp => new RolePermission(rp.RoleId, rp.PermissionId));

            context.RolePermissions.AddRange(missing);
        }

        // ─── User → Role assignment ───────────────────────────────────────────────
        private static void SeedUserRole(ApplicationDbContext context)
        {
            var existingPairs = context.UserRoles
                .IgnoreQueryFilters()
                .Select(ur => new ValueTuple<Guid, Guid>(ur.UserId, ur.RoleId))
                .ToHashSet();

            if (!existingPairs.Contains((SuperAdminUserId, SuperAdminRoleId)))
                context.UserRoles.Add(new UserRole(SuperAdminUserId, SuperAdminRoleId));
        }
    }
}
