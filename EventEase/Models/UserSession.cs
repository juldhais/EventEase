namespace EventEase.Models;

public class UserSession
{
    public string UserId { get; set; } = Guid.NewGuid().ToString();
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public DateTime SessionStartTime { get; set; } = DateTime.Now;
    public List<int> RegisteredEventIds { get; set; } = new();
    public List<Registration> Registrations { get; set; } = new();
}
