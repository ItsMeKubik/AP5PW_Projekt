using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Utulek.Infrastructure;
using Utulek.Web.Models;

namespace Utulek.Web.Controllers;

public class HomeController : Controller
{
    private readonly UtulekDbContext _context;
    public HomeController(UtulekDbContext context)
        {
            _context = context;
        }
    public IActionResult Index()
    {
        var carousels = _context.Carousels.Include(c => c.Animal).ToList();
        return View(carousels);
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
