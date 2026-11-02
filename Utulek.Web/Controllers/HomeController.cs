using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Utulek.Application.Abstraction;
using Utulek.Infrastructure;
using Utulek.Web.Models;

namespace Utulek.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICarouselService _carouselService;
    public HomeController(ICarouselService carouselService)
        {
            _carouselService = carouselService;
        }
    public IActionResult Index()
    {
        // 1. Získáme obrázky pro slider
        var carousels = _carouselService.GetAllCarousels(includeProperties: "Animal").ToList();
        
        // 2. Pošleme je do View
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
