namespace LendingSystem.Core.Modules.Customers.Application.UseCases.PreviewCustomerAddress
{
    /// <summary>
    /// Resultado devuelto al frontend cuando se logra resolver una dirección.
    ///
    /// Se devuelve también la latitud y longitud originales para:
    /// - facilitar depuración,
    /// - confirmar qué punto fue resuelto,
    /// - mantener trazabilidad entre el pin del mapa y la dirección mostrada.
    /// </summary>
    public sealed record PreviewCustomerAddressResult(
        string Address,
        double Latitude,
        double Longitude);
}
