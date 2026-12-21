using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Controllers;


[Route("Booked")]
public class MovieCustomerController : Controller
{
    List<MovieCustomer> booking = new List<MovieCustomer>();
    List<Customer> firstList = new List<Customer>();
    public MovieCustomerController()
    {    
        firstList = new List<Customer>
        {
            new Customer {Id=1,Name="C1"},
            new Customer {Id=2,Name="C2"},
            new Customer {Id=322,Name="C322"}
        };
        booking = new List<MovieCustomer>
            {
                new MovieCustomer
                {
                    Movie={Id=1,Name="Movie1"},
                    Customers=firstList
                },
                new MovieCustomer
                {
                    Movie={Id=2,Name="Movie2"},
                    Customers=
                    {
                        new Customer {Id=1,Name="C1"},
                        new Customer {Id=25,Name="C25"},
                        new Customer {Id=11,Name="C11"}
                    }
                },
                new MovieCustomer
                {
                    Movie={Id=3,Name="Movie3"},
                    Customers=
                    {
                        new Customer {Id=1,Name="C1"},
                        new Customer {Id=6,Name="C6"},
                        new Customer {Id=7,Name="C7"}
                    }
                }
                    
            };
    }
    [Route("")]
    public IActionResult Index()
    {
        
        return View(booking);
    }

    [Route("Search/{id}")]
    public IActionResult CustomerDetails(int id)
    {
        foreach(var c in firstList)
        {
            if(id == c.Id)
            {
                return Content("Client avec id"+id+" trouvé");
            }
        }
        return Content("Client introuvable");
    }

}