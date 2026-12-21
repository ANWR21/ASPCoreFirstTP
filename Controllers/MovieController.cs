using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Controllers;

[Route("Movie")]
public class MovieController : Controller
{
            Movie movie = new Movie {
            Id = 1, Name="Movie1"
        };

        List<Movie> movies = new List<Movie>()
        {
            new Movie {Id=2,Name="Mov2"},
            new Movie {Id=3,Name="Mov3"},
            new Movie {Id=4,Name="Mov4"}
        };

    public IActionResult Index()
    {
        return View(movies);
    }
    [Route("Edit/{id}")]
    public IActionResult Edit(int id)
    {
        return Content("Test Id" + id);
    }

    [Route("released/{year:int:length(4)}/{month:int:range(1,12)?}")]

    public IActionResult Released(int year, int month)
    {
        return Content("year: "+year +" month: "+month);
    }

    [Route("Details")]
    public IActionResult Details()
    {
        return View(movies);
    }
}
