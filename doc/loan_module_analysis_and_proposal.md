# Análisis del Módulo de Préstamos y Propuesta de Plantillas (Multi-tenant)

Este documento detalla el diagnóstico del estado actual del módulo de préstamos en el backend .NET y presenta una propuesta de diseño para integrar "Productos o Plantillas de Préstamo" (`loan_products` o `loan_templates`) sin alterar el código actual de forma inmediata.

---

## 1. Diagnóstico del Estado Actual

### A. Modelado de la Entidad `Loan`
La clase [Loan](file:///C:/Users/Williams/Documents/Pedro/backend/LendingSystem.Core/Modules/Loans/Domain/Entities/Loan.cs) hereda de `BaseEntity` y se compone de:
* **TenantId (UUID):** Para aislar el préstamo en la base de datos de forma multi-empresa.
* **CustomerId (UUID):** Relación directa con el prestatario ([Customer](file:///C:/Users/Williams/Documents/Pedro/backend/LendingSystem.Core/Modules/Customers/Domain/Customer.cs)).
* **CreatedByCollectorId (UUID):** Vinculado al cobrador ([Collector](file:///C:/Users/Williams/Documents/Pedro/backend/LendingSystem.Core/Modules/Collectors/Domain/Entities/Collector.cs)) que registró el préstamo.
* **Capital y Finanzas (Money):**
  * `PrincipalAmount`: Capital original prestado.
  * `InterestRate`: Tasa de interés (ej: `0.20` para `20%`).
  * `TotalDue`: Monto total a pagar (fórmula: `PrincipalAmount * (1 + InterestRate)`).
  * `OutstandingBalance`: Saldo pendiente que amortiza según se registran los pagos.
* **Fechas:** `StartDate` (inicio) y `DueDate` (límite de vencimiento).
* **Estado:** Enum `LoanStatus` (`Active`, `Paid`, `Refinanced`, `Overdue`).
* **Relaciones:** Colección de `Installments` (cuotas planificadas) y `Payments` (pagos recibidos).

### B. Campos en la Tabla `loans` (Físicos en PostgreSQL)
Mapeados en el [ApplicationDbContext.cs](file:///C:/Users/Williams/Documents/Pedro/backend/LendingSystem.Infrastructure/Persistence/ApplicationDbContext.cs#L115-L156):
* `id` (uuid, PK)
* `tenant_id` (uuid, FK a `tenants`)
* `customer_id` (uuid, FK a `customers`)
* `collector_id` (uuid, FK a `collectors`, mapeado desde `CreatedByCollectorId`)
* `principal_amount` (numeric 18,2)
* `interest_rate` (numeric 5,4)
* `term_in_days` (int)
* `total_due` (numeric 18,2)
* `outstanding_balance` (numeric 18,2)
* `status` (varchar)
* `start_date` (timestamp)
* `due_date` (timestamp)
* `is_deleted` (boolean, Soft Delete)
* `deleted_at` (timestamp)
* `created_at` / `updated_at` (auditoría)

### C. Generación de Cuotas (`Installments`)
Al instanciar el préstamo, se invoca `GenerateSchedule(firstPaymentDate, skipSundays: true)`. Este método:
1. Divide el `TotalDue` entre `TermInDays` para obtener un monto base por cuota (`installmentBaseAmount`), redondeado a 2 decimales.
2. Crea secuencialmente cada cuota sumándole un día a la fecha.
3. **Exclusión de Domingos:** Si se detecta un domingo, se traslada esa cuota automáticamente al día siguiente (lunes).
4. **Ajuste por Redondeo:** El último installment absorbe cualquier diferencia de centavos para asegurar que la suma de las cuotas coincida exactamente con `TotalDue`.

---

## 2. Flujo de Negocio: Otorgar un Préstamo (Collector APK)

### A. Datos Requeridos y Origen (Seguridad del Token vs Body)

Para evitar fraude y suplantación de identidad, la información se divide así:

| Campo | Origen | Razón de Seguridad |
| :--- | :--- | :--- |
| **`tenant_id`** | **JWT Claim** (`tenant_id`) | Resuelto automáticamente por el filtro global del backend. Impide que un cobrador de la Empresa A registre préstamos en la Empresa B. |
| **`CreatedByCollectorId`** | **JWT Claim** (`collector_id`) | Se extrae directamente de las claims del token móvil del cobrador. No se recibe en el JSON para evitar suplantaciones. |
| **`CustomerId`** | **JSON Body** | ID del cliente receptor del dinero (seleccionado por el cobrador en la APK). |
| **`Amount`** | **JSON Body** | Monto físico del capital entregado al prestatario. |
| **`InterestRate`** | **JSON Body** (Actualmente) | Tasa aplicada (ej: `0.20`). *En el diseño propuesto pasará a ser resuelto por el ID del Producto.* |
| **`TermInDays`** | **JSON Body** (Actualmente) | Duración en días. *En el diseño propuesto pasará a ser resuelto por el ID del Producto.* |
| **`FirstPaymentDate`** | **JSON Body** | Fecha del primer cobro de cuota planificada en la APK. |

---

## 3. Validaciones de Negocio Requeridas

Antes de guardar el préstamo y emitir el cronograma, se ejecutan las siguientes validaciones en cascada:

1. **Aislamiento Multi-tenant del Cliente:** El `CustomerId` provisto debe existir bajo el mismo `TenantId` del cobrador autenticado.
2. **Aislamiento del Cobrador:** Se valida que el cobrador creador exista y esté activo en el tenant.
3. **Regla de Préstamo Activo Único:** El cliente no debe tener ningún otro préstamo con estado `Active` u `Overdue`.
4. **Monto y Plazo Positivos:** El capital (`Amount`) debe ser mayor a cero; el plazo (`TermInDays`) debe ser superior a cero.
5. **Tasa de Interés Coherente:** El interés no puede ser negativo ni excesivo (máx. 500%).
6. **Fecha de Primer Pago en Futuro:** La fecha `FirstPaymentDate` debe ser igual o posterior a la fecha del servidor (`UtcNow.Date`).

---

## 4. Propuesta de Arquitectura: Plantillas de Préstamo (`loan_products`)

Para evitar que los cobradores elijan tasas y plazos libres e inconsistentes, se propone la creación del módulo de **Productos de Préstamo** (`loan_products`).

### A. Estructura de la Tabla `loan_products`

```mermaid
erDiagram
    tenants ||--o{ loan_products : "posee"
    loan_products ||--o{ loans : "aplica_a"
    customers ||--o{ loans : "recibe"
    collectors ||--o{ loans : "crea"
    loans ||--|{ installments : "contiene"

    loan_products {
        uuid id PK
        uuid tenant_id FK
        string name "Ej: Diario 30 días 20%"
        numeric interest_rate "0.2000"
        integer term_in_days "30"
        string payment_frequency "Daily, Weekly"
        boolean exclude_sundays "true"
        boolean is_active "true"
    }
```

```sql
CREATE TABLE loan_products (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL REFERENCES tenants(id) ON DELETE CASCADE,
    name VARCHAR(100) NOT NULL,
    interest_rate NUMERIC(5,4) NOT NULL,
    term_in_days INT NOT NULL,
    payment_frequency VARCHAR(20) NOT NULL DEFAULT 'Daily',
    exclude_sundays BOOLEAN NOT NULL DEFAULT TRUE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE
);

CREATE INDEX idx_loan_products_tenant ON loan_products(tenant_id);
```

### B. Flujo Futuro de Otorgamiento (Con Productos)

1. El Administrador del Tenant define en el dashboard web los productos permitidos (ej. *"Diario 24 días al 15%"*).
2. La APK del cobrador descarga la lista de productos activos para su tenant.
3. El cobrador selecciona el cliente, el producto de la lista, e ingresa el monto del préstamo.
4. Al enviar la petición:
   ```json
   {
     "customerId": "019f3507-ef83-7a14-9cdd-bf63557b36a9",
     "loanProductId": "019f35a1-7cc3-7080-bd32-5e45a2781cc3",
     "amount": 1000.00,
     "firstPaymentDate": "2026-07-07T00:00:00Z"
   }
   ```
5. El backend busca el `loanProductId` en la base de datos, valida que pertenezca al tenant del cobrador, y **copia automáticamente la tasa de interés y el plazo** desde el producto de préstamo para generar el cronograma.

---

## 5. Estrategia de Coexistencia y Plan de Cambios

Para no romper el funcionamiento de las integraciones actuales mientras se desarrolla e implementa esta nueva funcionalidad, se sugerere seguir esta hoja de ruta:

### A. Coexistencia Temporal
* Se mantiene el endpoint actual (`POST /api/v1/loans`) recibiendo `interestRate` y `termInDays` directamente en el payload.
* Se crea en paralelo la nueva entidad `LoanProduct` y su correspondiente endpoint de asignación.
* Una vez que las apps móviles estén actualizadas para enviar `loanProductId`, se depreca el endpoint directo.

### B. Impacto en los Archivos del Proyecto
Cuando se apruebe el cambio, se realizarán modificaciones en:
1. **Entidad `Loan`:** Añadir propiedad `Guid? LoanProductId` y relación de navegación opcional hacia `LoanProduct`.
2. **DbContext:** Agregar mapeo físico de la tabla `loan_products` y configurar su filtro global multi-tenant.
3. **Caso de Uso `CreateLoan`:** Modificar el `CreateLoanCommand` y `CreateLoanCommandHandler` para cargar la configuración del producto si se provee `LoanProductId` en la petición.
4. **Migración:** Crear la migración física de EF Core para la tabla `loan_products` y la nueva columna en `loans`.
