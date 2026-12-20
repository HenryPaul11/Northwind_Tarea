using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindLab.Data;
using NorthwindLab.Models;
namespace NorthwindLab.Controllers;
public class HomeController(NorthwindContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var totals = new Dictionary<string, int>();
        totals["TotalCategories"] = await context.Categories.CountAsync();
        totals["TotalCustomers"] = await context.Customers.CountAsync();
        totals["TotalEmployees"] = await context.Employees.CountAsync();
        totals["TotalOrders"] = await context.Orders.CountAsync();
        totals["TotalProducts"] = await context.Products.CountAsync();
        totals["TotalRegions"] = await context.Regions.CountAsync();
        totals["TotalShippers"] = await context.Shippers.CountAsync();
        totals["TotalSuppliers"] = await context.Suppliers.CountAsync();
        totals["TotalTerritories"] = await context.Territories.CountAsync();
        totals["TotalUsStates"] = await context.UsStates.CountAsync();
        totals["TotalOrderDetails"] = await context.OrderDetails.CountAsync();
        totals["TotalEmployeeTerritories"] = await context.EmployeeTerritories.CountAsync();
        return View(totals);
    }
    public IActionResult Privacy() => View();
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
