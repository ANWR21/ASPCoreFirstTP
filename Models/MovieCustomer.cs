namespace ASPCoreFirstApp.Models;



public class MovieCustomer
{
    public Movie Movie {get; set;} = new Movie();
    public List<Customer> Customers {get; set;} = new List<Customer>();
    
}