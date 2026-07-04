namespace LendingSystem.Frontend.Models.Requests
{
    public sealed class CreateTenantWithAdminRequest
    {
        public string TenantName { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string Ruc { get; set; } = string.Empty;
        public string AdminFullName { get; set; } = string.Empty;
        public string AdminEmail { get; set; } = string.Empty;
        public string AdminPassword { get; set; } = string.Empty;
    }
}
