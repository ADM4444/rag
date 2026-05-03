using HogwartsAdminWeb.Data;
using HogwartsAdminWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace HogwartsAdminWeb.Services;

public class HouseChatService : IHouseChatService
{
    private readonly ApplicationDbContext _db;
    public HouseChatService(ApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<HouseMessage>> GetMessagesAsync(Houses house) =>
        await _db.HouseMessages.Include(m => m.User).Where(m => m.House == house).OrderByDescending(m => m.SentAtUtc).Take(50).ToListAsync();

    public async Task AddMessageAsync(string userId, Houses house, string message)
    {
        _db.HouseMessages.Add(new HouseMessage { UserId = userId, House = house, Message = message });
        await _db.SaveChangesAsync();
    }
}
