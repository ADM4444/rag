using HogwartsAdminWeb.Models;

namespace HogwartsAdminWeb.Services;

public interface IHouseChatService
{
    Task<IReadOnlyList<HouseMessage>> GetMessagesAsync(Houses house);
    Task AddMessageAsync(string userId, Houses house, string message);
}
