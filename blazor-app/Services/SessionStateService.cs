// Services/SessionStateService.cs - State management for user sessions
using blazor_app.Models;

namespace blazor_app.Services;

public class SessionStateService
{
    public User? CurrentUser { get; private set; }

    public event Action? OnChange;

    public void SetUser(User user)
    {
        CurrentUser = user;
        NotifyStateChanged();
    }

    public void ClearUser()
    {
        CurrentUser = null;
        NotifyStateChanged();
    }

    public bool IsLoggedIn => CurrentUser != null;

    private void NotifyStateChanged() => OnChange?.Invoke();
}
