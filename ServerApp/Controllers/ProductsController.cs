using Microsoft.AspNetCore.Mvc;
using ServerApp.Models;

namespace ServerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<Product> Get()
        {
            return new List<Product>
            {
                new Product { Id = 1, Name = "Widget", Price = 19.99, Stock = 100 },
                new Product { Id = 2, Name = "Gadget", Price = 29.99, Stock = 50 },
                new Product { Id = 3, Name = "Thingamajig", Price = 9.99, Stock = 200 }
            };
        }
    }
}
