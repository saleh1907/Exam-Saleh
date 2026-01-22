using System.Diagnostics;
using System.Threading.Tasks;
using ExamSalehTagiyev.Contexts;
using ExamSalehTagiyev.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamSalehTagiyev.Controllers;

public class HomeController(AppDbContext _context) : Controller
{
   public async Task<IActionResult> Index()
    {
        var employee = await _context.Employees.Select(x => new EmployeeGetVM()
        {
            Id = x.Id,
            Name = x.Name,
            ImagePath = x.ImagePath,
            Position = x.Position,
            TeamName = x.Team.Name
        }).ToListAsync();
        return View(employee);
    }
    [Authorize(Roles ="Member")]
    public IActionResult Test()
    {
        return Ok("Test");
    }
}
