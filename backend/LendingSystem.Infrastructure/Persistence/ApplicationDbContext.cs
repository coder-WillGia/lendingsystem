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
using LendingSystem.Core.Modules.LauncherSecrets.Domain.Entities;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Entities;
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
        public DbSet<CustomerReservation> CustomerReservations => Set<CustomerReservation>();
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

        // LoanConfigurations table
        public DbSet<LoanConfiguration> LoanConfigurations => Set<LoanConfiguration>();

        // SecretLauncherCodes table
        public DbSet<SecretLauncherCode> SecretLauncherCodes => Set<SecretLauncherCode>();

        // ApkBuilds table
        public DbSet<ApkBuild> ApkBuilds => Set<ApkBuild>();

        // CollectorCashSessions table
        public DbSet<CollectorCashSession> CollectorCashSessions => Set<CollectorCashSession>();

        // CashBoxSettings table
        public DbSet<CashBoxSettings> CashBoxSettings => Set<CashBoxSettings>();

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
            modelBuilder.Entity<CustomerReservation>().HasQueryFilter(e => CurrentTenantId == null || e.TenantId == CurrentTenantId);
            modelBuilder.Entity<Loan>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<Payment>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<Collector>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<CashMovement>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<Expense>().HasQueryFilter(e => (CurrentTenantId == null || e.TenantId == CurrentTenantId) && !e.IsDeleted);
            modelBuilder.Entity<CollectorAppCredential>().HasQueryFilter(e => CurrentTenantId == null || e.TenantId == CurrentTenantId);
            modelBuilder.Entity<SecretLauncherCode>().HasQueryFilter(e => CurrentTenantId == null || e.TenantId == CurrentTenantId);
            modelBuilder.Entity<ApkBuild>().HasQueryFilter(e => CurrentTenantId == null || e.TenantId == CurrentTenantId);
            modelBuilder.Entity<CollectorCashSession>().HasQueryFilter(e => CurrentTenantId == null || e.TenantId == CurrentTenantId);
            modelBuilder.Entity<CashBoxSettings>().HasQueryFilter(e => CurrentTenantId == null || e.TenantId == CurrentTenantId);
            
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
                entity.ToTable("loans", t => t.HasComment("Almacena los préstamos otorgados a los clientes."));
                entity.Property(e => e.TenantId).HasColumnName("tenant_id").HasComment("Identificador de la empresa (tenant) a la que pertenece el préstamo.");
                entity.Property(e => e.CustomerId).HasColumnName("customer_id").HasComment("Identificador del cliente prestatario.");
                entity.Property(e => e.CreatedByCollectorId).HasColumnName("created_by_collector_id").IsRequired(false).HasComment("Identificador del cobrador o caja central que originó y aprobó el préstamo.");
                entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id").IsRequired().HasComment("Identificador del usuario (administrador o cobrador) que registró el préstamo.");
                entity.Property(e => e.LoanConfigId).HasColumnName("loan_config_id").HasComment("Identificador de la configuración de plazo y tasa de interés aplicada.");
                entity.Property(e => e.InterestRate).HasColumnName("interest_rate").HasPrecision(5, 4).HasComment("Tasa de interés aplicada al préstamo en formato decimal (ej: 0.1890 para 18.90%).");
                entity.Property(e => e.TermInDays).HasColumnName("term_in_days").HasComment("Plazo total del préstamo expresado en días.");
                entity.Property(e => e.Status).HasColumnName("status").HasConversion<string>().HasComment("Estado actual del préstamo (ej: Pending, Active, Paid, Defaulted).");
                entity.Property(e => e.StartDate).HasColumnName("start_date").HasComment("Fecha y hora de inicio del préstamo.");
                entity.Property(e => e.DueDate).HasColumnName("due_date").HasComment("Fecha de vencimiento final del préstamo (local de negocio).");
                entity.Property(e => e.FirstPaymentDate).HasColumnName("first_payment_date").HasComment("Fecha del primer pago planificado (local de negocio).");
                entity.Property(e => e.LastPaymentDate).HasColumnName("last_payment_date").HasComment("Fecha del último pago planificado (local de negocio).");
                entity.Property(e => e.ExcludeSundays).HasColumnName("exclude_sundays").HasComment("Indica si se excluyen los domingos del cronograma de cobro.");
                entity.Property(e => e.TotalInstallments).HasColumnName("total_installments").HasComment("Cantidad real de cuotas cobrables generadas.");

                entity.OwnsOne(e => e.PrincipalAmount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("principal_amount").HasPrecision(18, 2).HasComment("Monto principal prestado originalmente (capital sin intereses).");
                });

                entity.OwnsOne(e => e.TotalDue, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("total_to_pay").HasPrecision(18, 2).HasComment("Monto total a pagar por el cliente (capital más intereses).");
                });

                entity.OwnsOne(e => e.OutstandingBalance, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("outstanding_balance").HasPrecision(18, 2).HasComment("Saldo pendiente por pagar actual del préstamo.");
                });

                entity.HasOne(e => e.Customer)
                    .WithMany()
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.LoanConfiguration)
                    .WithMany()
                    .HasForeignKey(e => e.LoanConfigId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(e => e.CreatedByUserId)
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
                entity.ToTable("payment_schedules", t => t.HasComment("Cuotas o amortizaciones planificadas para el pago de un préstamo (cronograma de pagos)."));
                entity.Property(e => e.LoanId).HasColumnName("loan_id").HasComment("Identificador del préstamo al que pertenece esta cuota.");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id").HasComment("Identificador de la empresa (tenant).");
                entity.Property(e => e.InstallmentNumber).HasColumnName("installment_number").HasComment("Número secuencial de la cuota (ej: 1, 2, 3, etc.).");
                entity.Property(e => e.DueDate).HasColumnName("due_date").HasComment("Fecha límite de pago de esta cuota (local de negocio).");
                entity.Property(e => e.PaidAt).HasColumnName("paid_at").HasComment("Fecha y hora en la que se terminó de pagar esta cuota.");
                entity.Property(e => e.Status).HasColumnName("status").HasConversion<string>().HasComment("Estado actual de la cuota (ej: Pending, Paid, Overdue).");

                entity.OwnsOne(e => e.Amount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2).HasComment("Monto total planificado a pagar en esta cuota.");
                });

                entity.OwnsOne(e => e.AmountPaid, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("paid_amount").HasPrecision(18, 2).HasComment("Monto que ya ha sido pagado de esta cuota.");
                });
            });

            // LoanConfiguration mapping
            modelBuilder.Entity<LoanConfiguration>(entity =>
            {
                entity.ToTable("loan_configurations", t => t.HasComment("Almacena la configuración de plazos y tasas de interés predefinidas para los préstamos."));
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").HasComment("Identificador único de la configuración.");
                entity.Property(e => e.TermInDays).HasColumnName("term_in_days").IsRequired().HasComment("Plazo total del préstamo expresado en días.");
                entity.Property(e => e.InterestRate).HasColumnName("interest_rate").HasPrecision(5, 2).IsRequired().HasComment("Tasa de interés expresada en porcentaje (ej: 18.90 para 18.90%).");
                entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true).HasComment("Indica si la configuración está activa para nuevos préstamos.");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired().HasComment("Fecha de creación del registro.");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasComment("Fecha de última actualización del registro.");
            });

            // Payment mapping
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("payments", t => t.HasComment("Transacciones de pago realizadas por los clientes para amortizar sus cuotas."));
                entity.Property(e => e.LoanId).HasColumnName("loan_id").HasComment("Identificador del préstamo asociado al pago.");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id").HasComment("Identificador de la empresa (tenant).");
                entity.Property(e => e.CollectorId).HasColumnName("collector_id").HasComment("Identificador del cobrador que recibió y registró el dinero.");
                entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id").HasComment("Identificador del usuario (operador o administrador) que registró el cobro.");
                entity.Property(e => e.PaidAt).HasColumnName("paid_at").HasComment("Fecha y hora exacta en la que se efectuó el pago.");
                entity.Property(e => e.CollectionAddress).HasColumnName("collection_address").HasMaxLength(300).HasComment("Dirección física aproximada donde se recolectó el pago.");
                entity.Property(e => e.Notes).HasColumnName("notes").HasMaxLength(500).HasComment("Comentarios u observaciones adicionales sobre el pago.");

                entity.OwnsOne(e => e.AmountPaid, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount_paid").HasPrecision(18, 2).HasComment("Monto en efectivo pagado por el cliente.");
                });

                entity.OwnsOne(e => e.Location, loc =>
                {
                    loc.Property(l => l.Latitude).HasColumnName("latitude").HasComment("Coordenada de latitud del dispositivo al registrar el pago.");
                    loc.Property(l => l.Longitude).HasColumnName("longitude").HasComment("Coordenada de longitud del dispositivo al registrar el pago.");
                });

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(e => e.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // CashMovement mapping
            modelBuilder.Entity<CashMovement>(entity =>
            {
                entity.ToTable("cash_movements", t => t.HasComment("Registro de movimientos de caja chica, transferencias de dinero o rendición de cuentas."));
                entity.Property(e => e.TenantId).HasColumnName("tenant_id").HasComment("Identificador de la empresa (tenant).");
                entity.Property(e => e.CollectorId).HasColumnName("collector_id").HasComment("Identificador del cobrador involucrado en el movimiento.");
                entity.Property(e => e.Timestamp).HasColumnName("timestamp").HasComment("Fecha y hora del movimiento de efectivo.");
                entity.Property(e => e.Type).HasColumnName("type").HasConversion<string>().HasComment("Tipo de movimiento (ej: CashIn, CashOut).");
                entity.Property(e => e.Description).IsRequired().HasColumnName("description").HasMaxLength(200).HasComment("Explicación o detalle del propósito del movimiento.");
                entity.Property(e => e.AuthorizedById).HasColumnName("authorized_by_id").HasComment("Identificador del administrador que autorizó la transacción.");

                entity.OwnsOne(e => e.Amount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2).HasComment("Monto total del dinero movilizado.");
                });
            });

            // CollectorCashSession mapping
            modelBuilder.Entity<CollectorCashSession>(entity =>
            {
                entity.ToTable("collector_cash_sessions");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.CollectorId).HasColumnName("collector_id");
                entity.Property(e => e.OpenedAt).HasColumnName("opened_at");
                entity.Property(e => e.ClosedAt).HasColumnName("closed_at");
                entity.Property(e => e.Status).HasColumnName("status").HasConversion<string>();
                entity.Property(e => e.StartingCash).HasColumnName("starting_cash").HasPrecision(12, 2);
                entity.Property(e => e.DeclaredCash).HasColumnName("declared_cash").HasPrecision(12, 2);
                entity.Property(e => e.Difference).HasColumnName("difference").HasPrecision(12, 2);
                entity.Property(e => e.Notes).HasColumnName("notes");
            });

            // CashBoxSettings mapping
            modelBuilder.Entity<CashBoxSettings>(entity =>
            {
                entity.ToTable("cash_box_settings");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.DefaultOpeningAmount).HasColumnName("default_opening_amount").HasPrecision(12, 2);
                entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");
                entity.HasIndex(e => e.TenantId).IsUnique().HasDatabaseName("ux_cash_box_settings_tenant");
            });

            // Expense mapping
            modelBuilder.Entity<Expense>(entity =>
            {
                entity.ToTable("expenses", t => t.HasComment("Registro de gastos operativos o viáticos reportados por los cobradores."));
                entity.Property(e => e.TenantId).HasColumnName("tenant_id").HasComment("Identificador de la empresa (tenant).");
                entity.Property(e => e.CollectorId).HasColumnName("collector_id").HasComment("Identificador del cobrador que efectuó el gasto.");
                entity.Property(e => e.ExpenseDate).HasColumnName("expense_date").HasComment("Fecha en la que se incurrió en el gasto.");
                entity.Property(e => e.ExpenseCategoryId).HasColumnName("expense_category_id").HasComment("Identificador del rubro o categoría de gasto.");
                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(300).HasComment("Detalle descriptivo del gasto realizado.");
                entity.Property(e => e.ReceiptPhotoUrl).HasColumnName("receipt_photo_url").HasMaxLength(500).HasComment("Enlace de la fotografía del comprobante de pago o boleta.");
                entity.Property(e => e.ExpenseAddress).HasColumnName("expense_address").HasMaxLength(300).HasComment("Dirección física donde se realizó la compra o consumo.");
                entity.Property(e => e.Status).HasColumnName("status").HasConversion<string>().HasComment("Estado actual de aprobación del gasto (ej: Pending, Approved, Rejected).");
                entity.Property(e => e.AdminComment).HasColumnName("admin_comment").HasMaxLength(500).HasComment("Observaciones o comentarios del administrador al evaluar el gasto.");
                entity.Property(e => e.ApprovedById).HasColumnName("approved_by_id").HasComment("Identificador del administrador que evaluó el gasto.");
                entity.Property(e => e.ApprovedAt).HasColumnName("approved_at").HasComment("Fecha y hora de aprobación/rechazo.");

                entity.OwnsOne(e => e.Amount, d =>
                {
                    d.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2).HasComment("Monto gastado.");
                });

                entity.OwnsOne(e => e.Location, loc =>
                {
                    loc.Property(l => l.Latitude).HasColumnName("latitude").HasComment("Coordenada de latitud de la ubicación geográfica del gasto.");
                    loc.Property(l => l.Longitude).HasColumnName("longitude").HasComment("Coordenada de longitud de la ubicación geográfica del gasto.");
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
