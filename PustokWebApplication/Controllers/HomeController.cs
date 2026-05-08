using Microsoft.AspNetCore.Mvc;
using MVCTask__.DAL;
using MVCTask__.Models;

namespace MVCTask__.Controllers
{
    public class HomeController : Controller
    {
        public readonly AppDBContext _context;

        public HomeController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Product> products = new List<Product>
            {
                new Product { Name = "Phone", Price = 100m, Brand = "Samsung" ,ImageUrl="product-1.jpg"},
                new Product { Name = "Laptop", Price = 300m, Brand = "Apple",ImageUrl = "product-14.jpg" },
                new Product { Name = "Television", Price = 2000m, Brand = "Sony" , ImageUrl = "product-11.jpg"},
                new Product { Name = "Washing Machine", Price = 500m, Brand = "Samsung",ImageUrl = "product-10.jpg" },
                new Product { Name = "Scooter", Price = 300m, Brand = "Ulby" , ImageUrl = "product-12.jpg"},

            };
            _context.AddRange(products);
            _context.SaveChanges();
            return View(products);
        }
    }
}
