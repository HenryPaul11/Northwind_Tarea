using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class RegionsController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Region> Query() => _context.Regions;
    private async Task Lists(Region? row = null)
    {
        
        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index()
    {
        return View(await Query().AsNoTracking().OrderBy(x => x.RegionId).ToListAsync());
    }
    public async Task<IActionResult> Details(short RegionId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.RegionId == RegionId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Region()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RegionId,RegionDescription")] Region row)
    {
        row.RegionId = 0;
        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(short RegionId)
    {
        var row = await _context.Regions.FirstOrDefaultAsync(x => x.RegionId == RegionId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short RegionId, [Bind("RegionId,RegionDescription")] Region row)
    {
        var existing = await _context.Regions.FirstOrDefaultAsync(x => x.RegionId == RegionId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.RegionDescription = row.RegionDescription;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(short RegionId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.RegionId == RegionId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short RegionId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.RegionId == RegionId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
