using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Presentation.Controllers;

public class AccountController : Controller
{
    [HttpPost]
    public IActionResult Logout()
    {
        return RedirectToAction("Index", "Home");
    }
}
