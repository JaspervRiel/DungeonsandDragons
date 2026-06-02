using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mywebsite.Models;
using MyWebsite.Models;

namespace MyWebsite.Controllers;

public class HomeController : Controller
{
    private readonly DndDbContext _context;
    public HomeController(DndDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult CharOverview()
    {
        var characters = _context.Characters.ToList();
        return View(characters);
    } 
    public IActionResult CreateChar(int? id)
    {
        if(id != null)
        {
            var character = _context.Characters.SingleOrDefault(c => c.Id == id);
            if (character != null)
            {
                return View(character);
            }
        }
        return View();
    }
    public IActionResult DeleteChar(int id)
    {
        var character = _context.Characters.SingleOrDefault(c => c.Id == id);
        if (character != null)
        {
            _context.Characters.Remove(character);
            _context.SaveChanges();
        }
        return RedirectToAction("CharOverview");
    }
    public IActionResult CreateCharForm(Character character)
    {
        _context.Characters.Add(character);
        _context.SaveChanges();
        return RedirectToAction("Charoverview");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
