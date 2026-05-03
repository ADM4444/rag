using HogwartsAdminWeb.Data;
using HogwartsAdminWeb.Models;
using HogwartsAdminWeb.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HogwartsAdminWeb.Controllers;

public class ChatbotController : Controller
{
    private readonly IRagChatService _rag;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;
    public ChatbotController(IRagChatService rag, UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    { _rag = rag; _userManager = userManager; _db = db; }

    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Ask(string prompt)
    {
        var response = await _rag.AskAsync(prompt);
        var user = await _userManager.GetUserAsync(User);
        _db.ChatbotMessages.Add(new ChatbotMessage { UserId = user?.Id, Prompt = prompt, Response = response });
        await _db.SaveChangesAsync();
        ViewBag.Prompt = prompt; ViewBag.Response = response;
        return View("Index");
    }
}
