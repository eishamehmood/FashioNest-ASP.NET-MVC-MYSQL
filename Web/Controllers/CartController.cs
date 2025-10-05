
using Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using Web.Models;


public class CartController : Controller
{
    
    public IActionResult Cart()
    {
        // Initialize the cart
        List<Product> cart = new List<Product>();

        // Retrieve the JSON string from the session
        string cartJson = HttpContext.Session.GetString("Cart");

        // Ensure the JSON string is not null or empty
        if (!string.IsNullOrEmpty(cartJson))
        {
            // Deserialize the JSON string back into a list of Product objects
            cart = JsonConvert.DeserializeObject<List<Product>>(cartJson);
        }

        // Pass the cart to the view
        return View(cart);
    }


    // GET: Cart/Checkout

    
    [Authorize(Policy = "RequireAuthenticatedUser")]

    [HttpGet]
    public ActionResult Checkout()
    {
        //getting the email of login user
        var email = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";
        ViewBag.Email = email;

        ViewModel v = new ViewModel();

        // Initialize the cart
        List<Product> cart = new List<Product>();

        // Retrieve the JSON string from the session
        string cartJson = HttpContext.Session.GetString("Cart");

        // Ensure the JSON string is not null or empty
        if (!string.IsNullOrEmpty(cartJson))
        {
            // Deserialize the JSON string back into a list of Product objects
            cart = JsonConvert.DeserializeObject<List<Product>>(cartJson);
        }

        ProductRepository repository = new ProductRepository();
        v.Products = cart; // storing the list of products into view model form the cart sessions

        CategoryRepository cat_repository = new CategoryRepository();
        v.Categories = cat_repository.GetCategories().ToList(); // storing the categories into view model
      
        return View("Checkout",v);
    }

    // GET: Cart/TrackOrder
    public ActionResult TrackOrder()
    {
        // Action method for tracking orders
        return View("TrackOrder");
    }

    public ActionResult OrderTracking()
    {
        // Action method for tracking orders
        return View("OrderTracking");
    }
}
