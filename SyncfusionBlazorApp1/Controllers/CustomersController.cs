using Microsoft.AspNetCore.Mvc;
using SyncfusionBlazorApp1.Models;

namespace SyncfusionBlazorApp1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        // GET: api/customers
        [HttpGet]
        public ActionResult<IEnumerable<Customer>> Get()
        {
            // In-memory sample data
            var customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", Country = "USA" },
                new Customer { Id = 2, Name = "Bob Smith", Email = "bob@example.com", Country = "UK" },
                new Customer { Id = 3, Name = "Charlie Brown", Email = "charlie@example.com", Country = "Canada" },
                new Customer { Id = 4, Name = "Diana Prince", Email = "diana@example.com", Country = "Germany" },
                new Customer { Id = 5, Name = "Ethan Hunt", Email = "ethan@example.com", Country = "France" }
            };

            return Ok(customers);
        }
    }
}
