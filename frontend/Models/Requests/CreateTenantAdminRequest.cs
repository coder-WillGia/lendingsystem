namespace LendingSystem.Frontend.Models.Requests
{
    public sealed class CreateTenantAdminRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
    }
}
