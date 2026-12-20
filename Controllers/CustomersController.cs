using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;

public class CustomersController(NorthwindContext context) : CrudController
{
    private readonly NorthwindContext _context = context;
    private IQueryable<Customer> Query() => _context.Customers;
    private async Task Lists(Customer? row = null)
    {

        await Task.CompletedTask;
    }
    public async Task<IActionResult> Index()
    {
        var clientes = await _context.Customers
            .Where(c => c.ContactTitle != null
                && EF.Functions.ILike(c.ContactTitle, "%Sales%")
                && EF.Functions.ILike(c.CompanyName, "%a%")
                && (c.Country == null || !EF.Functions.ILike(c.Country, "Germany")))
            .OrderByDescending(c => c.ContactName)
            .ThenBy(c => c.CompanyName)
            .Skip(2)
            .Take(3)
            .ToListAsync();
        return View(clientes);
    }
    public async Task<IActionResult> Details(string CustomerId)
    {
        var row = await Query().AsNoTracking().FirstOrDefaultAsync(x => x.CustomerId == CustomerId);
        return row == null ? NotFound() : View(row);
    }
    public async Task<IActionResult> Create() { await Lists(); return View(new Customer()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer row)
    {

        if (ModelState.IsValid)
        {
            _context.Add(row);
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Edit(string CustomerId)
    {
        var row = await _context.Customers.FirstOrDefaultAsync(x => x.CustomerId == CustomerId);
        if (row == null) return NotFound();
        await Lists(row); return View(row);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string CustomerId, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer row)
    {
        var existing = await _context.Customers.FirstOrDefaultAsync(x => x.CustomerId == CustomerId);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.CompanyName = row.CompanyName;
            existing.ContactName = row.ContactName;
            existing.ContactTitle = row.ContactTitle;
            existing.Address = row.Address;
            existing.City = row.City;
            existing.Region = row.Region;
            existing.PostalCode = row.PostalCode;
            existing.Country = row.Country;
            existing.Phone = row.Phone;
            existing.Fax = row.Fax;
            if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        }
        await Lists(row); return View(row);
    }
    public async Task<IActionResult> Delete(string CustomerId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.CustomerId == CustomerId);
        return row == null ? NotFound() : View(row);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string CustomerId)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.CustomerId == CustomerId);
        if (row == null) return NotFound();
        _context.Remove(row);
        if (await SaveAsync(_context)) return RedirectToAction(nameof(Index));
        return View(row);
    }
}
