using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web.Models;
using Newtonsoft.Json;
using Domain.Entity;

namespace Web.Controllers
{
    public class OrderController : Controller
    {
      
        
        [HttpPost]
        // Parameters matching the checkout form
        public ActionResult Order(
        string Email,
        string Country,
        string FirstName,
        string LastName,
        string Address,
        string City,
        string Zip,
        string PhoneNumber,
        string paymentMethod,
        string CreditCardName,
        string CreditCardNumber,
        string DebitCardName,
        string DebitCardNumber,
        decimal Bill)
        {
            // Get the logged-in user's email
            var e = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";

            // Get the logged-in user's user ID (if you have it as a claim)
            var userId = User.Identity.IsAuthenticated
                ? ((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.NameIdentifier)?.Value
                : "Anonymous";

            // Create the order object
            Order order_obj = new Order
            {
                Email = Email,
                CreatedDate = DateTime.UtcNow,
                userId = userId,
                PhoneNumber = PhoneNumber,
                FirstName = FirstName,
                LastName = LastName,
                Address = Address,
                City = City,
                Zip = Zip,
                Country = Country,
                bill = Bill,
                PaymentMethod = paymentMethod,
                CardName = paymentMethod == "CreditCard" ? CreditCardName : DebitCardName,
                CardNumber = paymentMethod == "CreditCard" ? CreditCardNumber : DebitCardNumber,
          

            };

            // Assuming OrderRepository is a repository to handle adding orders
            OrderRepository obj = new OrderRepository();
            obj.AddOrder(order_obj); // Adding the order to the database

            // Get the last inserted order ID from the Order table
            int lastOrderId = obj.GetLastOrderId(); // You need to implement this in your repository

            // Get the list of products from the cart session
            List<Product> cart = new List<Product>();
            string cartJson = HttpContext.Session.GetString("Cart");

            if (!string.IsNullOrEmpty(cartJson))
            {
                cart = JsonConvert.DeserializeObject<List<Product>>(cartJson);
            }

            // Save the products in the orderDescription table
            foreach (var p in cart)
            {
                OrderDescription orderDescription = new OrderDescription
                {
                    orderId = lastOrderId,  // Set the last order ID here
                    productId = p.Id  // Assuming 'p.Id' is the product's ID
                };

                obj.AddOrderDescription(orderDescription);
            }



            //Updating the Quantity of the proroduct after the order Placement
            ProductRepository productRepository = new ProductRepository();

            foreach (var p in cart)
            {
                productRepository.UpdateProductQuantity(p.Id, p.Quantity);
            }


            // Optionally, clear the cart after order is placed
            HttpContext.Session.Remove("Cart");

            // Redirect to the Order Confirmation page
            return RedirectToAction("OrderConfirmation");
        }


        public ActionResult OrderConfirmation()
        {
            return View();
        }
    }
}


