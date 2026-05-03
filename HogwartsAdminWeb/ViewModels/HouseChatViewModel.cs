using HogwartsAdminWeb.Models;

namespace HogwartsAdminWeb.ViewModels;

public class HouseChatViewModel
{
    public Houses House { get; set; }
    public IReadOnlyList<HouseMessage> Messages { get; set; } = new List<HouseMessage>();
    public string Message { get; set; } = string.Empty;
}
