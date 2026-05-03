using HogwartsAdminWeb.Models;

namespace HogwartsAdminWeb.Services;

public class HouseSortingService : IHouseSortingService
{
    public Houses RandomHouse()
    {
        var values = Enum.GetValues<Houses>();
        return values[Random.Shared.Next(values.Length)];
    }
}
