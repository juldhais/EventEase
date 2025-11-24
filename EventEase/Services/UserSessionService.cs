using EventEase.Models;

namespace EventEase.Services;

public class UserSessionService
{
    private UserSession _currentSession = new();
    
    public event Action? OnSessionChanged;

    public UserSession CurrentSession => _currentSession;

    public void UpdateUserInfo(string name, string email)
    {
        _currentSession.UserName = name;
        _currentSession.Email = email;
        NotifyStateChanged();
    }

    public void AddRegistration(Registration registration)
    {
        _currentSession.Registrations.Add(registration);
        if (!_currentSession.RegisteredEventIds.Contains(registration.EventId))
        {
            _currentSession.RegisteredEventIds.Add(registration.EventId);
        }
        NotifyStateChanged();
    }

    public bool IsRegisteredForEvent(int eventId)
    {
        return _currentSession.RegisteredEventIds.Contains(eventId);
    }

    public List<Registration> GetUserRegistrations()
    {
        return _currentSession.Registrations;
    }

    public int GetTotalRegistrations()
    {
        return _currentSession.Registrations.Count;
    }

    public TimeSpan GetSessionDuration()
    {
        return DateTime.Now - _currentSession.SessionStartTime;
    }

    private void NotifyStateChanged() => OnSessionChanged?.Invoke();
}
