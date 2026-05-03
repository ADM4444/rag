using HogwartsAdminWeb.Models;
using HogwartsAdminWeb.Services;
using HogwartsAdminWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HogwartsAdminWeb.Controllers;

[Authorize]
public class HouseController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHouseChatService _chatService;

    public HouseController(UserManager<ApplicationUser> userManager, IHouseChatService chatService)
    {
        _userManager = userManager; _chatService = chatService;
    }

    public async Task<IActionResult> Room()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction("Login", "Account");
        var messages = await _chatService.GetMessagesAsync(user.House);
        return View(new HouseChatViewModel { House = user.House, Messages = messages });
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(string message)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction("Login", "Account");
        if (!string.IsNullOrWhiteSpace(message)) await _chatService.AddMessageAsync(user.Id, user.House, message.Trim());
        return RedirectToAction(nameof(Room));
    }
}
