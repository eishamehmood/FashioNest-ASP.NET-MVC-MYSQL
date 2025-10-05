using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Web.Models;

namespace Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public ViewResult Index()
        {
            ViewModel v = new ViewModel();

            ProductRepository repository = new ProductRepository();
            v.Products = repository.GetProduct().ToList(); // storing the list of products into view model

            CategoryRepository cat_repository = new CategoryRepository();
            v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model
            return View(v);
        }


        //Action method for the search functionality 27 sep 2024
        [HttpGet]
        public IActionResult Search(string keyword)
        {
            ViewModel v = new ViewModel();
            CategoryRepository cat_repository = new CategoryRepository();
            v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model

            ProductRepository p = new ProductRepository();
            v.Products=p.Search(keyword).ToList();//get all the products that can match to the search input

            //v.Products=p.GetProduct().ToList();
            return View(v);
        }
    }
}
