using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mywebsite.Models;
using MyWebsite.Models;
namespace MyWebsite.Controllers;

public class HomeController : Controller
{
    private readonly DndDbContext _context;
    private readonly CharService charService = new CharService();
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
        character.HP = charService.AverageHP(character.Level, character.HitDie);
        character.Id = _context.Characters.Count() + 1;
        _context.Characters.Add(character);
        _context.SaveChanges();
        return RedirectToAction("Charoverview");
    }
    public IActionResult EditChar(int id)
    {
        var character = _context.Characters.SingleOrDefault(c => c.Id == id);
        if (character != null)
        {
            return View(character);
        }
        return RedirectToAction("CharOverview");
    }
    public IActionResult EditCharForm(Character Newcharacter)
    {
        var oldcharacter = _context.Characters.SingleOrDefault(c => c.Id == Newcharacter.Id);
        if (oldcharacter != null)
        {
            _context.Characters.Remove(oldcharacter);
            Newcharacter.HP = charService.AverageHP(Newcharacter.Level, Newcharacter.HitDie);
            _context.Characters.Add(Newcharacter);
            _context.SaveChanges();
        }
        return RedirectToAction("CharOverview");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
