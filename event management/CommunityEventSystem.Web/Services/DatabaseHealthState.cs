namespace CommunityEventSystem.Web.Services;

public sealed class DatabaseHealthState
{
    public bool IsReady { get; private set; }
    public string Message { get; private set; } = "Checking database…";

    public void SetReady(string message = "Database connected")
    {
        IsReady = true;
        Message = message;
    }

    public void SetFailed(string message)
    {
        IsReady = false;
        Message = message;
    }
}
