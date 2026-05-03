namespace HogwartsAdminWeb.Services;

public interface IRagChatService
{
    Task<string> AskAsync(string prompt);
}
