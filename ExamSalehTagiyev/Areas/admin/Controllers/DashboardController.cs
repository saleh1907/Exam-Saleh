using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamSalehTagiyev.Areas.admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Member")]

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
