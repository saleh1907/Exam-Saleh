using System.Threading.Tasks;
using ExamSalehTagiyev.Contexts;
using ExamSalehTagiyev.Models;
using ExamSalehTagiyev.ViewModels.EmployeeViewModels;
using ExamSalehTagiyev.ViewModels.TeamViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamSalehTagiyev.Areas.admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Member")]

public class TeamController(AppDbContext _context) : Controller
{

    public async Task<IActionResult> Index()
    {
        var team = await _context.Teams.Select(x => new TeamGetVM()
        {
            Id = x.Id,
            Name = x.Name,

        }).ToListAsync();
        return View(team);
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(TeamCreateVM vm)
    {

        if (!ModelState.IsValid)
            return View(vm);

        Team team = new()
        {
            Name = vm.Name
        };
        await _context.AddAsync(team);
        await _context.SaveChangesAsync();


        return RedirectToAction(nameof(Index));


    }
    public async Task<IActionResult> Delete(int id)
    {

        if (!ModelState.IsValid)
            return View();

        var team = await _context.Teams.FindAsync(id);

        if (team is null)
            return NotFound();

        _context.Remove(team);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Update(int id)
    {
        var team = await _context.Teams.FindAsync(id);

        if (team is null)
            return NotFound();

        TeamUpdateVM vm = new()
        {
            Id = team.Id,
            Name = team.Name,

        };

        return View(vm);
    }
    [HttpPost]
    public async Task<IActionResult> Update(TeamUpdateVM vm)
    {

        if (!ModelState.IsValid)
            return View(vm);
        var existTeam = await _context.Teams.FindAsync(vm.Id);

        if (existTeam is null)
        {
            return NotFound();
        }
        existTeam.Name = vm.Name;
        _context.Teams.Update(existTeam);
        await _context.SaveChangesAsync();


        return RedirectToAction(nameof(Index));
    }
}