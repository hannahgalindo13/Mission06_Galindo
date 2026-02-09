using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Galindo.Models;

namespace Mission06_Galindo.Controllers;

public class HomeController : Controller
{
    private MovieCollectionContext _context;
    
    public HomeController(MovieCollectionContext temp) //Constructor
    {
        _context = temp;
    }
    
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GettoKnowJoel()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult AddMovies()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult AddMovies(AddMovie response)
    {
        _context.Movies.Add(response); //Add record to the database
        _context.SaveChanges();
        
        return View("Confirmation", response);
    }
}