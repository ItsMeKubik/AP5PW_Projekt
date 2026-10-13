using Microsoft.AspNetCore.Mvc;

public class AnimalsController : Controller
{
    public IActionResult Cats()
    {
        return View();
    }
        public IActionResult Dogs()
    {
        return View();
    }
        public IActionResult Parrots()
    {
        return View();
    }
        public IActionResult Hamsters()
    {
        return View();
    }
}