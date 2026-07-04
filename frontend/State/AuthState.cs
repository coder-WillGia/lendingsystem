using System;

namespace LendingSystem.Frontend.State
{
    public sealed class AuthState
    {
        public bool IsAuthenticated { get; private set; }
        public string? Token { get; private set; }
        public string? UserRole { get; private set; }
        public Guid? UserId { get; private set; }

        public event Action? OnChange;

        public void Login(string token, Guid userId, string role)
        {
            Token = token;
            UserId = userId;
            UserRole = role;
            IsAuthenticated = true;
            NotifyStateChanged();
        }

        public void Logout()
        {
            Token = null;
            UserId = null;
            UserRole = null;
            IsAuthenticated = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
