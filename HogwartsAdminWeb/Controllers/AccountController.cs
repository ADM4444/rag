using HogwartsAdminWeb.Models;
using HogwartsAdminWeb.Services;
using HogwartsAdminWeb.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HogwartsAdminWeb.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IHouseSortingService _sorter;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IHouseSortingService sorter)
    {
        _userManager = userManager; _signInManager = signInManager; _sorter = sorter;
    }

    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var house = vm.LetTheHatDecide ? _sorter.RandomHouse() : vm.House ?? Houses.Gryffindor;
        var user = new ApplicationUser { UserName = vm.Email, Email = vm.Email, House = house };
        var result = await _userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
            return View(vm);
        }
        await _signInManager.SignInAsync(user, false);
        return RedirectToAction("Room", "House");
    }

    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, false, false);
        if (!result.Succeeded) { ModelState.AddModelError("", "Invalid login."); return View(vm); }
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
