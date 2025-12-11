using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CarRental.FrontOffice.Models;

namespace CarRental.FrontOffice.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly CarRental.Data.CarRentalDbContext _context;

    public HomeController(ILogger<HomeController> logger, CarRental.Data.CarRentalDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var featuredCars = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(
            _context.Vehicles.Where(v => v.IsAvailable).Take(3));
        return View(featuredCars);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
