namespace HogwartsAdminWeb.Models;

public class ChatbotMessage
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public string Response { get; set; } = string.Empty;
    public DateTime AskedAtUtc { get; set; } = DateTime.UtcNow;
}
