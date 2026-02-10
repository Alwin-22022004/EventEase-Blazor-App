namespace EventEase.Services
{
    public class UserSessionService
    {
        public string? CurrentUserName { get; private set; }
        public bool IsUserRegistered => !string.IsNullOrEmpty(CurrentUserName);

        public event Action? OnSessionChanged;

        public void SetUser(string name)
        {
            CurrentUserName = name;
            OnSessionChanged?.Invoke();
        }

        public void ClearUser()
        {
            CurrentUserName = null;
            OnSessionChanged?.Invoke();
        }
    }
}
