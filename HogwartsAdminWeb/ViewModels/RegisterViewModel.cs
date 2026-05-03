using HogwartsAdminWeb.Models;
using System.ComponentModel.DataAnnotations;

namespace HogwartsAdminWeb.ViewModels;

public class RegisterViewModel
{
    [Required] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
    [Required] [Compare("Password")] public string ConfirmPassword { get; set; } = string.Empty;
    public Houses? House { get; set; }
    public bool LetTheHatDecide { get; set; }
}
