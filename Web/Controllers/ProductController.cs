using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Components.Forms;
using Domain.Entity;
using Application.UseCases;
using Web.Models;

namespace FASHIONEST_IDENTITY.Controllers
{
    public class ProductController : Controller
    {
        List<Product> cart;

        //I have made a costructor and the object of the IRepository interface for the dependecy Injection
        //Product controller have been modified all the Men,Unstitched...Action method for dapper Inction on 20/9/2024
        private readonly EntityService<Category> repo_category;
        private readonly EntityService<Product> repo;

        public ProductController(EntityService<Product> r, EntityService<Category> repo_category)
        {
            repo = r;
            this.repo_category=repo_category;   
        }

        //public ActionResult Sale()
        //{
        //    ViewModel v = new ViewModel();

        //    ProductRepository repository = new ProductRepository();
        //    v.Products = repository.GetProduct().ToList(); // storing the list of products into view model

        //    CategoryRepository cat_repository = new CategoryRepository();
        //    v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model

        //    return View("Sale", v); // passing the ViewModel object to the view
        //}


        //Thses are the changes that have been made for the dependecy Injection
        //IRepository<Product> repo;
        //public ProductController(IRepository<Product> r) { 
        //    repo = r;
        //}


        //this is just the actio method for the lab for add to card functionality using cokkie 
        [HttpGet]
        public IActionResult products()
        {
            
            return View(repo.Get_All().ToList());//object of Interface to for dependency Injection
        }






        //This is he action method that uses the cookies to save the products(add to cart) in cookies


        //[HttpPost]
        //public IActionResult AddToCart(string Id, string ProductDescription, decimal Price,string ImageUrl,string Type, int Quantity)
        //{
        //    Product product = new Product
        //    {
        //        Id = Id,
        //        ProductDescription = ProductDescription,
        //        Price = Price,
        //        Quantity = Quantity,
        //        ImageUrl=ImageUrl,
        //        Type = Type
        //    };
        //    string cartJson = string.Empty;

        //    try
        //    {
        //        // Check if the "Cart" cookie exists
        //        if (HttpContext.Request.Cookies.ContainsKey("Cart"))
        //        {
        //            // Retrieve and deserialize the existing cart
        //            var cartCookie = HttpContext.Request.Cookies["Cart"];
        //            cart = JsonConvert.DeserializeObject<List<Product>>(cartCookie) ?? new List<Product>();
        //        }
        //        else
        //        {
        //            // Initialize a new cart if the cookie does not exist
        //            cart = new List<Product>();
        //        }

        //        // Add the new product to the cart
        //        cart.Add(product);

        //        // Serialize the cart back to a JSON string
        //        cartJson = JsonConvert.SerializeObject(cart);

        //        // Store the serialized cart in TempData as it can only store simple type just like int or string
        //        TempData["Cart"] = cartJson;

        //        // Store the updated cart in the cookie
        //        CookieOptions options = new CookieOptions
        //        {
        //           // Expires = DateTime.Now.AddDays(1),
        //            HttpOnly = true,
        //            Secure = HttpContext.Request.IsHttps // Set Secure to true only if HTTPS is used
        //        };
        //        HttpContext.Response.Cookies.Append("Cart", cartJson, options);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error and handle it as necessary
        //        // You could log this error to a file or database, or simply return an error view/message
        //        Console.WriteLine(ex.Message);
        //        // Optionally, return an error view or message
        //        return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
        //    }

        //    // Fetch the products list to pass to the view just to return back to the product view after add to cart
        //    ProductRepository repository = new ProductRepository();
        //    var productList = repository.GetProduct().ToList();

        //   return View("products", productList);
        //    //return View((object)cartJson);

        //}



        //this action method use the session to save the add to cart products

        //[HttpPost]


        //public IActionResult AddToCart(string Id, string Name, string Description, decimal Price, string ImageUrl, string Type, string Color, string FabricMaterial, int Quantity)
        //{
        //    // Create a new Product object with the additional properties
        //    Product product = new Product
        //    {
        //        Id = Id,
        //        Name = Name,  // Added Name
        //        Description = Description,
        //        Price = Price,
        //        Quantity = Quantity,
        //        ImageUrl = ImageUrl,
        //        Type = Type,
        //        Color = Color,            // New property for Color
        //        FabricMaterial = FabricMaterial // New property for FabricMaterial
        //    };

        //    string cartJson = string.Empty;
        //    List<Product> cart = new List<Product>();

        //    try
        //    {
        //        // Check if the "Cart" session exists
        //        string cartSession = HttpContext.Session.GetString("Cart");
        //        if (!string.IsNullOrEmpty(cartSession))
        //        {
        //            // Retrieve and deserialize the existing cart
        //            cart = JsonConvert.DeserializeObject<List<Product>>(cartSession) ?? new List<Product>();
        //        }

        //        // Add the new product to the cart
        //        cart.Add(product);

        //        // Serialize the cart back to a JSON string
        //        cartJson = JsonConvert.SerializeObject(cart);

        //        // Store the serialized cart in the session
        //        HttpContext.Session.SetString("Cart", cartJson);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error and handle it as necessary
        //        Console.WriteLine(ex.Message);
        //        // Optionally, return an error view or message
        //        return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
        //    }


        //    // Redirect to the Cart action method in CartController
        //    return RedirectToAction("Cart", "Cart");
        //}



        //5 oct 2024 this action method that now also incorpate ajex/jquery
        [HttpPost]
        public JsonResult AddToCart(string Id, string Name, string Description, decimal Price, string ImageUrl, string Type, string Color, string FabricMaterial, int Quantity)
        {
            Product product = new Product
            {
                Id = Id,
                Name = Name,
                Description = Description,
                Price = Price,
                Quantity = Quantity,
                ImageUrl = ImageUrl,
                Type = Type,
                Color = Color,
                FabricMaterial = FabricMaterial
            };

            string cartJson = string.Empty;
            List<Product> cart = new List<Product>();

            try
            {
                string cartSession = HttpContext.Session.GetString("Cart");
                if (!string.IsNullOrEmpty(cartSession))
                {
                    cart = JsonConvert.DeserializeObject<List<Product>>(cartSession) ?? new List<Product>();
                }

                cart.Add(product);
                cartJson = JsonConvert.SerializeObject(cart);
                HttpContext.Session.SetString("Cart", cartJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Json(new { success = false, message = "An error occurred while processing your request." });
            }

            return Json(new { success = true, message = "Product added to cart successfully!" });
        }





        //A view to delete the cookie
        public IActionResult deletecart()
        {
            Response.Cookies.Delete("Cart");
            return View();

        }

        //this action method is used to get the number of products in the cart 5 oct 2024
        public int GetCartCount()
        {
            string cartSession = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartSession))
            {
                return 0;
            }

            List<Product> cart = JsonConvert.DeserializeObject<List<Product>>(cartSession);
            int x = 0;
            foreach(var p in cart)
            {
                x+=p.Quantity;
            }
            return x;

           // return cart?.Count ?? 0;
        }



        //action method to show the product details
        [HttpPost]
        public ActionResult product_details(string Id, string Name, string Description, decimal Price, string ImageUrl, string Type, string Color, string FabricMaterial, int Quantity)
        {
            Product product = new Product();
            product.Id = Id;
            product.Name = Name;
            product.Description = Description;
            product.Price = Price;
            product.ImageUrl = ImageUrl;
            product.Type = Type;
            product.Color = Color;
            product.FabricMaterial = FabricMaterial;
            product.Quantity = Quantity;

            //view model object
            ViewModel v = new ViewModel();
            v.Products=new List<Product> { product };//Add the product to the class
            v.Categories=repo_category.Get_All().ToList();


            return View(v);
        }


        public ActionResult UNSTITCHED()
        {
            ViewModel v = new ViewModel();

            //ProductRepository repository = new ProductRepository();
            //v.Products = repository.GetProduct().ToList(); // storing the list of products into view model
            v.Products=repo.Get_All().ToList();

            //CategoryRepository cat_repository = new CategoryRepository();
            //v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model
            v.Categories=repo_category.Get_All().ToList();
            return View("UNSTITCHED",v);
        }

        public ActionResult READY_TO_WEAR()
        {
            ViewModel v = new ViewModel();
            //ProductRepository repository = new ProductRepository();
           // v.Products = dapper.Get_All().ToList(); // storing the list of products into view model
           v.Products=repo.Get_All().ToList();

            // CategoryRepository cat_repository = new CategoryRepository();
            //v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model
            v.Categories=repo_category.Get_All().ToList();
            return View("READY_TO_WEAR",v);
        }

        public ActionResult NEW_IN()
        {
            ViewModel v = new ViewModel();

            // ProductRepository repository = new ProductRepository();
            //v.Products = repository.GetProduct().ToList(); // storing the list of products into view model
            v.Products=repo.Get_All().ToList();

            //CategoryRepository cat_repository = new CategoryRepository();
            //v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model
            v.Categories=repo_category.Get_All().ToList();
            return View("NEW_IN",v);
        }

        public ActionResult MAN()
        {
            ViewModel v = new ViewModel();

            // ProductRepository repository = new ProductRepository();
            //v.Products = repository.GetProduct().ToList(); // storing the list of products into view model
            v.Products=repo.Get_All().ToList();

            //CategoryRepository cat_repository = new CategoryRepository();
            //v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model
            v.Categories=repo_category.Get_All().ToList();
            return View("MAN",v);
        }


      
        public ActionResult BEAUTY_AND_ACCESSORIES()
        {
            ViewModel v = new ViewModel();

            // ProductRepository repository = new ProductRepository();
            //v.Products = repository.GetProduct().ToList(); // storing the list of products into view model
            v.Products=repo.Get_All().ToList();

            // CategoryRepository cat_repository = new CategoryRepository();
            // v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model
            v.Categories=repo_category.Get_All().ToList();
            return View("BEAUTY_AND_ACCESSORIES",v);
        }



        // GET: /Product/Details/{id}
        //public ActionResult Details(int id)
        //{
        //    // Action method for showing details of a specific product
        //    // Retrieve product details from the database or another data source using the provided id
        //    // Example: Product product = productService.GetProductById(id);
        //    //          return View("product_details", product);
        //    return View("product_details");
        //}


        //[HttpGet]
        //public ViewResult Add()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Add(Products product)
        //{



        //}
    }
}
