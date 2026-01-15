using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCamMVC.Contexts;
using SafeCamMVC.Models;
using SafeCamMVC.ViewModels.BranchViewModels;
using System.Threading.Tasks;

namespace SafeCamMVC.Areas.Admin.Controllers;
[Area("Admin")]

public class BranchController(AppDbContext _context) : Controller
{
    public IActionResult Index()
    {
        var branches = _context.Branches.Select(x => new BranchGetVM()
        {
            Id = x.Id,
            Name = x.Name
        }).ToListAsync();
        return View(branches);
    }


    public IActionResult Create()
    {
        return View();

    }

    [HttpPost]
    public async Task<IActionResult> Create(BranchCreateVM vm)
    {
        if (!ModelState.IsValid)
        {

            return View(vm);
        }

        Branch newBranch = new Branch()
        {
            Name = vm.Name
        };

        await _context.AddAsync(newBranch);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }


    public async Task<IActionResult> Delete(int id)
    {
        var deletedBranch =await _context.Branches.FindAsync(id);

        if (deletedBranch == null)
        {
            return NotFound();
        }

        _context.Branches.Remove(deletedBranch);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    [HttpGet]

    public async Task<IActionResult> Update(int id) {
        var branch = await _context.Branches.FindAsync(id);
        if (branch == null) return NotFound();

        var vm = new BranchUpdateVM()
        {
            Id=branch.Id,
            Name=branch.Name

        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(BranchUpdateVM vm) {
        if (!ModelState.IsValid) {
            return View(vm);
        }

        var existBranch = await _context.Branches.FirstOrDefaultAsync(x => x.Id == vm.Id);
        if (existBranch == null) {
            return NotFound();
        }

        existBranch.Name = vm.Name;

        existBranch.Name = vm.Name;

        _context.Branches.Update(existBranch);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
