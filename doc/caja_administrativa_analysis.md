# Análisis Arquitectónico: Caja Administrativa y Cobros por el Administrador

Este documento detalla el diagnóstico del flujo actual de creación de empresas (tenants), administradores, cobros y movimientos de caja, respondiendo a las preguntas formuladas y proponiendo una solución técnica basada en la **Opción A** para dar trazabilidad completa al negocio.

---

## 1. Respuestas al Cuestionario de Diagnóstico

### Q1. ¿Actualmente, cuando se crea un tenant, se crea automáticamente algún collector administrativo o caja de oficina?
**No.** En [CreateTenantCommandHandler.cs](file:///C:/Users/Williams/Documents/Pedro/backend/LendingSystem.Core/Modules/Auth/Application/CreateTenant/CreateTenantCommandHandler.cs), el handler solo realiza la inserción de la entidad `Tenant` y la del usuario `User` con el rol `Admin`. No se interactúa con el módulo de cobradores.

### Q2. ¿Actualmente, cuando se crea el administrador de una empresa, también se crea un registro en collectors?
**No.** El administrador solo se registra en la tabla `users` y se le asigna su rol en la tabla `rbac_user_roles`. La tabla `collectors` queda intacta.

### Q3. ¿El administrador actualmente existe solo en users o también queda vinculado a collectors?
**Existe únicamente en `users`.** No hay ningún enlace de base de datos ni de código que lo vincule con la entidad `Collector`.

### Q4. ¿El endpoint/controlador de pagos obliga a usar siempre el collector_id del usuario autenticado?
**No obligatoriamente para todos.** En [ProcessPaymentEndpoint.cs](file:///C:/Users/Williams/Documents/Pedro/backend/LendingSystem.WebApi/Modules/Payments/Api/ProcessPaymentEndpoint.cs), si el usuario autenticado tiene la claim `collector_id`, se le fuerza a usar su propio ID de cobrador. Pero si la claim no existe (caso de un Administrador), se le permite enviar el `CollectorId` en el cuerpo del JSON.

### Q5. Si el usuario autenticado es Admin, ¿el controlador permite registrar pagos o solo está pensado para Collector?
**Sí permite registrar pagos**, pero actualmente el Admin está obligado a especificar en el JSON el `CollectorId` de un cobrador real, lo cual termina metiendo el cobro en la caja de ese cobrador e interfiriendo con su balance diario.

### Q6. ¿Cómo se está creando actualmente el cash_movement cuando se registra un payment?
Se crea de la siguiente manera dentro de [ProcessPaymentCommandHandler.cs](file:///C:/Users/Williams/Documents/Pedro/backend/LendingSystem.Core/Modules/Payments/Application/ProcessPayment/ProcessPaymentCommandHandler.cs#L69-L76):
```csharp
var cashMovement = new CashMovement(
    tenantId.Value,
    request.CollectorId,
    CashMovementType.Inflow,
    request.Amount,
    $"Collection of installment - Loan ID: {loan.Id}",
    authorizedById: request.CollectorId // Se le pasa el mismo ID del cobrador
);
```

### Q7. ¿El cash_movement usa el mismo collector_id del payment?
**Sí.** Ambos toman el valor de `request.CollectorId`.

### Q8. ¿Existe algún campo como authorized_by_id o created_by_user_id que permita saber qué administrador registró realmente el cobro?
* **En `Payment`:** No. Solo se guarda `CollectorId`. No hay registro de qué usuario físico presionó el botón.
* **En `CashMovement`:** Existe la columna `authorized_by_id` (que apunta a `users.id`), pero el código actual le asigna erróneamente el `CollectorId` en lugar del ID del usuario administrador logueado.

### Q9. Si varios administradores usan la misma "Oficina Central", ¿cómo podemos distinguir qué administrador registró cada pago?
Con el modelo actual **es imposible**, ya que el pago solo se asocia a la entidad compartida `"Oficina Central"`. Necesitamos añadir un campo de auditoría en la tabla `payments` (ej. `created_by_user_id` de tipo `Guid`) y pasar el ID del administrador desde las claims del token JWT.

### Q10. ¿Ya existe alguna lógica parecida a "collector virtual" o "office collector"?
**No.** No existe ninguna referencia conceptual a cobradores virtuales en el código ni en la base de datos actual.

---

## 2. Propuesta de Solución: Opción A Mejorada (Auditable)

La **Opción A** (un único cobrador administrativo `"Oficina Central"` por cada Tenant) es la mejor alternativa porque mantiene el modelo consistente sin añadir tablas extra. Sin embargo, para que sea **100% auditable y segura**, proponemos el siguiente flujo estructurado:

### A. Creación Automática de "Oficina Central"
Al registrar un Tenant (Empresa) en el sistema, el handler de creación debe realizar las siguientes acciones en una sola transacción:
1. Crear el `Tenant` (Empresa).
2. Crear el `User` (Administrador inicial).
3. Crear un **`Collector` virtual** con el nombre `"Oficina Central"`. Para diferenciarlo fácilmente, podemos añadir una columna booleana `is_office_box` a la tabla `collectors` (default `false`, `true` para la oficina central).

```mermaid
sequenceDiagram
    participant Web/APK
    participant CreateTenantHandler
    participant DB (Neon)

    Web/APK->>CreateTenantHandler: POST /api/v1/tenants (Datos Empresa + Admin)
    CreateTenantHandler->>DB: 1. Insert Tenant
    CreateTenantHandler->>DB: 2. Insert Admin User
    CreateTenantHandler->>DB: 3. Insert Collector ("Oficina Central", is_office_box: true)
    DB-->>CreateTenantHandler: Ok Transaction
    CreateTenantHandler-->>Web/APK: 201 Created (TenantId)
```

### B. Registro y Auditoría del Cobro por el Administrador
Cuando el Administrador (ej: Pedro o María) registre un cobro:
1. El backend busca el cobrador de tipo oficina (`is_office_box = true`) correspondiente a su tenant.
2. Registra el pago en la tabla `payments` asignando:
   * `collector_id` = ID de **"Oficina Central"** (para que el dinero sume en el arqueo de caja central).
   * **`created_by_user_id`** = ID de **Pedro o María** (obtenido del token JWT, dando trazabilidad).
3. Registra el movimiento en `cash_movements` asignando:
   * `collector_id` = ID de **"Oficina Central"**.
   * **`authorized_by_id`** = ID de **Pedro o María** (JWT claims).

---

## 3. Plan de Cambios Mínimos Necesarios

Cuando decidas implementar este flujo, los pasos serán:

1. **Modificación de Entidades y Base de Datos:**
   * **`Collector`**: Añadir `bool IsOfficeBox { get; private set; }`.
   * **`Payment`**: Añadir `Guid? CreatedByUserId` (relación a `users.id` para auditoría).
   * **Mapeo EF Core:** Configurar las nuevas columnas y comentarios en español en `ApplicationDbContext.cs`.
   * **Migración:** Correr la migración correspondiente para actualizar las tablas físicas de Postgres.

2. **Modificación de Casos de Uso:**
   * **`CreateTenantCommandHandler`**: Instanciar y persistir automáticamente el cobrador virtual `"Oficina Central"` (`IsOfficeBox = true`).
   * **`ProcessPaymentCommandHandler`**: 
     * Si quien cobra es un Administrador, buscar el `collector_id` de `"Oficina Central"` de su tenant.
     * Guardar el ID del Administrador en `Payment.CreatedByUserId` y en `CashMovement.AuthorizedById`.
