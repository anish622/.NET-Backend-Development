using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using MvcDemoApp.Models;
using product_application.Models;

namespace product_application.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            List<Product> products = new List<Product>()
            {
                new Product { Id = 1, Name = "Laptop", Price = 55000 },
                new Product { Id = 2, Name = "Mobile", Price = 25000 },
                new Product { Id = 3, Name = "Headphones", Price = 2000 }
            };

            return View(products);
        }
    }
}
