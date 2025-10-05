
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Application.UseCases;
using Domain.Entity;
using Web.Models;





//in the admin controller that include the CRUD operations for the product class I have used the ajex method 5 oct 2024
//In project I have the view for the HttpPost method that are not required now as I am returning the JqueryString 


namespace Web.Controllers 
{ 
    [Authorize(Policy = "AdminPolicy")]
    public class AdminController : Controller
    {
        
        private readonly ILogger<AdminController> _logger;
        private readonly IWebHostEnvironment Env;

        //IRepostor objects and constructor will be modified for the Dependency Injection on 20/9/2024
        private readonly EntityService<Category> repo_category;
        private readonly EntityService<Product> repo;

        public AdminController(ILogger<AdminController> logger, IWebHostEnvironment en, EntityService<Product> r, EntityService<Category> repo_category)
        {
            _logger = logger;
            Env=en;
            repo = r;
            this.repo_category=repo_category;
        }


        //action methd for admin portal
        public IActionResult AdminPortal()
        {
            return View();
        }


        //oct 5 2024 I have used ajex/jquery for the add method the HttpGet will reamin the same but the HttpPost now will have
        //some of the changes I have comment the HttpPost mehtod that use that is simple file anf then we have the method that uses the ajex and reur the
        //JsonResult string that will be dosplayed in the pop up

        [HttpGet]
        public ActionResult Add()
        {
            //CategoryRepository categoryRepository = new CategoryRepository();
           // IRepository<Category> repository = new DapperRepository<Category>();
            return View(repo_category.Get_All().ToList());
        }



        
        //[HttpPost]
        //public ActionResult AddData(
        //string Id,
        //string Name,
        //string Description,
        //string Type,
        //decimal Price,
        //int Quantity,
        //string Color,
        //string FabricMaterial,
        //IFormFile ImageFile)
        //{
        //    // Get the dynamic path of wwwRoot first
        //    string wwwRoot = Env.WebRootPath;
        //    string path = Path.Combine(wwwRoot, "UploadedFiles"); // add the path to UploadedFiles dynamically

        //    // If directory does not exist, create it
        //    if (!Directory.Exists(path))
        //    {
        //        Directory.CreateDirectory(path);
        //    }

        //    // Process the file upload
        //    string fileName = Path.GetFileName(ImageFile.FileName);
        //    string compPath = Path.Combine(path, fileName); // complete path to the image

        //    using (FileStream stream = new FileStream(compPath, FileMode.Create))
        //    {
        //        ImageFile.CopyTo(stream);
        //    }

        //    // Convert the path to a relative URL for storing in the database
        //    int index = compPath.IndexOf("UploadedFiles");
        //    compPath = compPath.Substring(index);
        //    compPath = compPath.Replace('\\', '/');
        //    compPath = "/" + compPath;

        //    // Create a new Product object and populate it with form data
        //    Product product = new Product
        //    {
        //        Id = Id,
        //        Name = Name,
        //        Description = Description,
        //        Type = Type,
        //        Price = Price,
        //        Quantity = Quantity,
        //        Color = Color,
        //        FabricMaterial = FabricMaterial,
        //        ImageUrl = compPath
        //    };

        //    // Call repository to add the new product
        //    repo.Add(product);

        //    return View();
        //}


        //5 oct 2024

        [HttpPost]
        public JsonResult AddData(
             string Id,
             string Name,
             string Description,
             string Type,
             decimal Price,
             int Quantity,
             string Color,
             string FabricMaterial,
             IFormFile ImageFile)
        {
            try
            {
                // Get the dynamic path of wwwRoot first
                string wwwRoot = Env.WebRootPath;
                string path = Path.Combine(wwwRoot, "UploadedFiles"); // add the path to UploadedFiles dynamically

                // If directory does not exist, create it
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                // Process the file upload
                string fileName = Path.GetFileName(ImageFile.FileName);
                string compPath = Path.Combine(path, fileName); // complete path to the image

                using (FileStream stream = new FileStream(compPath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                // Convert the path to a relative URL for storing in the database
                int index = compPath.IndexOf("UploadedFiles");
                compPath = compPath.Substring(index);
                compPath = compPath.Replace('\\', '/');
                compPath = "/" + compPath;

                // Create a new Product object and populate it with form data
                Product product = new Product
                {
                    Id = Id,
                    Name = Name,
                    Description = Description,
                    Type = Type,
                    Price = Price,
                    Quantity = Quantity,
                    Color = Color,
                    FabricMaterial = FabricMaterial,
                    ImageUrl = compPath
                };

                // Call repository to add the new product
                repo.Add(product); // Assuming this method does not return any value

                return Json(new { success = true, message = "Product added successfully!" });
            }
            catch (Exception ex)
            {
                // Handle any errors that occurred during the operation
                return Json(new { success = false, message = ex.Message });
            }
        }





        public IActionResult viewProducts()
        {
            //ProductRepository repository = new ProductRepository();
            //return View(repository.GetProduct().ToList());

            //IRepository<Product> repository = new DapperRepository<Product>();

            var products = repo.Get_All();
            return View(products);
        }


        //Use the ajex/jquery for CRUD delete 5 oct 2024
        //The get method for the delete would remains the same but in the HttpPost there will be some changes like it will return the JsonResult or
        //string I have make another view Delete_products.cshtml that display the success message but it not requireed now as that would b shown by the 
        //JsonResult string

        [HttpGet]
        public ActionResult Delete()
        {
            //ProductRepository repository = new ProductRepository();
           // IRepository<Product> repository = new DapperRepository<Product>();
            return View(repo.Get_All().ToList());
        }

        [HttpPost]
        public JsonResult Delete_products(string Id)
        {
            try
            {
                // Call your repository to delete the product
                repo.Delete(Id);

                // Return a success response
                return Json(new { success = true, message = "Product deleted successfully!" });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return Json(new { success = false, message = "An error occurred while deleting the product: " + ex.Message });
            }
        }


        [HttpGet]
        public ActionResult Update()
        {
            //ProductRepository repository = new ProductRepository();
            ViewModel v = new ViewModel();

            //IRepository<Product> repository = new DapperRepository<Product>();
            v.Products = repo.Get_All().ToList(); // storing the list of products into view model

            //IRepository<Category> cat_repository = new DapperRepository<Category>();
            v.Categories = repo_category.Get_All().ToList(); // storing the categories into view model
            

            return View(v);
        }

        [HttpPost]
        public IActionResult Update_products(
    string Id,
    string Name,
    string Description,
    string Type,
    decimal Price,
    int Quantity,
    string Color,
    string FabricMaterial,
    IFormFile ImageFile)
        {
            try
            {
                // Get the dynamic path of wwwRoot first
                string wwwRoot = Env.WebRootPath;
                string path = Path.Combine(wwwRoot, "UploadedFiles"); // Add the path to UploadedFiles dynamically
                string compPath = null;

                // Check if a new image file was uploaded
                if (ImageFile != null)
                {
                    // If directory does not exist, create it
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    // Process the file upload
                    string fileName = Path.GetFileName(ImageFile.FileName);
                    compPath = Path.Combine(path, fileName); // Complete path to the image

                    using (FileStream stream = new FileStream(compPath, FileMode.Create))
                    {
                        ImageFile.CopyTo(stream);
                    }

                    // Convert the path to a relative URL for storing in the database
                    int index = compPath.IndexOf("UploadedFiles");
                    compPath = compPath.Substring(index);
                    compPath = compPath.Replace('\\', '/');
                    compPath = "/" + compPath;
                }

                // Create a new Product object and populate it with form data
                Product product = new Product
                {
                    Id = Id,
                    Name = Name,
                    Description = Description,
                    Type = Type,
                    Price = Price,
                    Quantity = Quantity,
                    Color = Color,
                    FabricMaterial = FabricMaterial,
                    ImageUrl = compPath // If compPath is null, the existing image path will be retained during the update process
                };

                // Call repository to update the product
                repo.Update(product);

                // Return success response
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log exception or handle it as needed
                return Json(new { success = false, error = ex.Message });
            }
        }











    }
}
