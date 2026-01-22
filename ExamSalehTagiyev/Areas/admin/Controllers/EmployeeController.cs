using System.Threading.Tasks;
using ExamSalehTagiyev.Contexts;
using ExamSalehTagiyev.Models;
using ExamSalehTagiyev.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExamSalehTagiyev.Areas.admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Member")]

public class EmployeeController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string _folderpath;

    public EmployeeController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        _folderpath = Path.Combine(_environment.WebRootPath, "images");
    }

    public async Task<IActionResult> Index()
    {
        var employee = await _context.Employees.Select(x=>new EmployeeGetVM()
        {
            Id=x.Id,
            Name=x.Name,
            ImagePath=x.ImagePath,
            Position=x.Position,
            TeamName=x.Team.Name
        }).ToListAsync();
        return View(employee);
    }
    public async Task<IActionResult> Create()
    {
        await _sendTeamWithViewBag();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeCreateVM vm)
    {
       await _sendTeamWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        var isExistteam = await _context.Teams.AnyAsync(x => x.Id == vm.TeamId);
        if (!isExistteam)
        {
            ModelState.AddModelError("TeamId","This team is not found");
            return View(vm);
        }
        if (vm.Image.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("image", "seklin olcusu 2mbdan cox ola bilmez");
            return View(vm);
        }
        if (!vm.Image.ContentType.Contains("image"))
        {
            ModelState.AddModelError("Image", "yalniz sekil formatinda data daxil ede bilersiniz");
            return View(vm);
        }

        string uniqufilename=Guid.NewGuid().ToString()+vm.Image.FileName;
   
        string path = Path.Combine(_folderpath, uniqufilename);
        using FileStream stream = new(path, FileMode.Create);

        await vm.Image.CopyToAsync(stream);


        Employee employee = new()
        {
            Name = vm.Name,
            Position = vm.Position,
            TeamId = vm.TeamId,
            ImagePath = uniqufilename
        };

        await _context.AddAsync(employee);
        await _context.SaveChangesAsync();


        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Update(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee is null)
            return NotFound();

        EmployeeUpdateVM vm = new()
        {
            Id = employee.Id,
            Name = employee.Name,
            Position = employee.Name,
            TeamId = employee.TeamId

        };
        await _sendTeamWithViewBag();
        return View(vm);
    }
    [HttpPost]
    public async Task<IActionResult> Update(EmployeeUpdateVM vm)
    {
        await _sendTeamWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        var isExistteam = await _context.Teams.AnyAsync(x => x.Id == vm.TeamId);
        if (!isExistteam)
        {
            ModelState.AddModelError("TeamId", "This team is not found");
            return View(vm);
        }

        var existEmployee = await _context.Employees.FindAsync(vm.Id);

        if (existEmployee is null)
        {
            return NotFound();
        }


        existEmployee.Name = vm.Name;
        existEmployee.Position = vm.Position;
        existEmployee.TeamId = vm.TeamId;

        if (vm.Image!=null)
        {
            if (vm.Image.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("image", "seklin olcusu 2mbdan cox ola bilmez");
                return View(vm);
            }
            if (!vm.Image.ContentType.Contains("image"))
            {
                ModelState.AddModelError("Image", "yalniz sekil formatinda data daxil ede bilersiniz");
                return View(vm);
            }

            string oldimage = Path.Combine(_folderpath, existEmployee.ImagePath);
            if (System.IO.File.Exists(oldimage))
                System.IO.File.Delete(oldimage);
          

            string uniqufilename = Guid.NewGuid().ToString() + vm.Image.FileName;
            string newpath = Path.Combine(_folderpath, uniqufilename);
            using FileStream stream = new(newpath, FileMode.Create);

            await vm.Image.CopyToAsync(stream);


            existEmployee.ImagePath = uniqufilename;
        }



        _context.Employees.Update(existEmployee);
        await _context.SaveChangesAsync();




        return RedirectToAction(nameof(Index));
    }



    public async Task<IActionResult> Delete(int id)
    {

        if (!ModelState.IsValid)
            return View();

        var employee= await _context.Employees.FindAsync(id);

        if (employee is null)
            return NotFound();

         _context.Remove(employee);
        await _context.SaveChangesAsync();


        string deleteimagepath = Path.Combine(_folderpath, employee.ImagePath);

        if(System.IO.File.Exists(deleteimagepath))
        System.IO.File.Delete(deleteimagepath);

        return RedirectToAction(nameof(Index));

    }

    private async Task _sendTeamWithViewBag()
    {
        var team = await _context.Teams.Select(t => new SelectListItem()
        {
            Value = t.Id.ToString(),
            Text = t.Name
        }).ToListAsync();

        ViewBag.Teams = team;
    }
}
