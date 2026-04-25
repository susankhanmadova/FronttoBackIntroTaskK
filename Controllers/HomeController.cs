using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using WebApplication5.Models;
using WebApplication5.Models.ViewModels;

namespace WebApplication5.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {


            List<Product> products = new List<Product>
{
    new Product { Id = 1, Title = "Bacardi 151 ", ImageUrl = "/assets/LiquorShopTemplate/images/prod-1.jpg", Price = 49.00m, Category="Brandy"},
    new Product { Id = 2, Title = "Jim Beam Kentucky Straight", ImageUrl = "/assets/LiquorShopTemplate/images/prod-2.jpg", Price = 69.00m, Category="Gin" },
    new Product { Id = 3, Title = "Citadelle", ImageUrl = "/assets/LiquorShopTemplate/images/prod-3.jpg", Price = 70.00m, Category="Rum" },
    new Product { Id = 4, Title = "The Glenlivet", ImageUrl = "/assets/LiquorShopTemplate/images/prod-4.jpg", Price = 69.00m, Category="Rum" },
    new Product { Id = 5, Title = "Black Label", ImageUrl = "/assets/LiquorShopTemplate/images/prod-5.jpg", Price = 49.00m, Category="Whiskey" },
    new Product { Id = 6, Title = "Macallan", ImageUrl = "/assets/LiquorShopTemplate/images/prod-6.jpg", Price = 49.00m, Category="Tequila" },
    new Product { Id = 7, Title = "Old Monk", ImageUrl = "/assets/LiquorShopTemplate/images/prod-7.jpg", Price = 69.00m, Category="Vodka" },
    new Product { Id = 8, Title = "Jameson Irish Whiskey", ImageUrl = "/assets/LiquorShopTemplate/images/prod-8.jpg", Price = 49.00m, Category="Whiskey" },
    new Product { Id = 9, Title = "Screwball", ImageUrl = "/assets/LiquorShopTemplate/images/prod-9.jpg", Price = 70.00m , Category="Whiskey"},
    new Product { Id = 10, Title = "Screwball", ImageUrl = "/assets/LiquorShopTemplate/images/prod-10.jpg", Price = 69.00m, Category="Whiskey" },
    new Product { Id = 11, Title = "McClelland's", ImageUrl = "/assets/LiquorShopTemplate/images/prod-11.jpg", Price = 70.00m, Category="Whiskey" },
    new Product { Id = 12, Title = "Plantation", ImageUrl = "/assets/LiquorShopTemplate/images/prod-12.jpg", Price = 49.00m, Category="Whiskey" }
};

            List<Slider> slider = new List<Slider>
            {
                  new Slider
                 {
                     Id = 1,
                     ImageUrl="/assets/LiquorShopTemplate/images/person_1.jpg",
                       Name = "Roger Scott",
                      Desc = "For away...",
                      Position = "Manager"


                 },
                    new Slider
    {
        Id = 2,
        ImageUrl = "/assets/LiquorShopTemplate/images/person_2.jpg",
        Name = "Emma Johnson",
        Position = "Sales Executive",
        Desc = "Focused on client satisfaction and creating long-term business relationships."
    },

    new Slider
    {
        Id = 3,
        ImageUrl = "/assets/LiquorShopTemplate/images/person_3.jpg",
        Name = "Daniel Brown",
        Position = "Store Supervisor",
        Desc = "Ensures daily operations run smoothly with high service standards."
    },

    new Slider
    {
        Id = 4,
        ImageUrl = "/assets/LiquorShopTemplate/images/person_4.jpg",
        Name = "Sophia Williams",
        Position = "Product Specialist",
        Desc = "Expert in premium beverage selection and product recommendations."
    }
};
        
         


            HomeVM vM = new HomeVM()
            {
                Products = products,
                Sliders = slider
            };

            return View(vM);
        }
    }
}