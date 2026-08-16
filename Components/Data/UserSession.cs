namespace EventEase.Data;

public class UserSession
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";

    public bool IsLoggedIn { get; set; } = false;

    public List<int> RegisteredEventIds { get; set; } = new();

    public void Login(string fullName, string email)
    {
        FullName = fullName;
        Email = email;
        IsLoggedIn = true;
    }

    public void RegisterForEvent(int eventId)
    {
        if (!RegisteredEventIds.Contains(eventId))
        {
            RegisteredEventIds.Add(eventId);
        }
    }

    public bool IsRegisteredForEvent(int eventId)
    {
        return RegisteredEventIds.Contains(eventId);
    }

    public void Logout()
    {
        FullName = "";
        Email = "";
        IsLoggedIn = false;
        RegisteredEventIds.Clear();
    }
}