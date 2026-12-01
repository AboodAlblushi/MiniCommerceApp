using Microsoft.AspNetCore.Mvc;
using MiniCommerceApp.Models;  // Your project namespace
using System.Collections.Generic;
using System.Linq;

namespace MiniCommerceApp.Controllers
{
    public class HomeController : Controller
    {
        // Dummy product list (would normally come from a database)
        public static List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "Apple MacBook Air Laptop", Price = 1671.00m, ImageUrl = "/images/Macbook.jpg" },
            new Product { Id = 2, Name = "Apple iPhone 16e", Price = 636.00m, ImageUrl = "/images/Iphone16.jpg" },
            new Product { Id = 3, Name = "Apple AirPods Max Over-Ear Headphones", Price = 610.00m, ImageUrl = "/images/AppleHeadphones.jpg" },
            new Product { Id = 4, Name = "Nintendo Olid - Switch Con (White - Joy)", Price = 342.00m, ImageUrl = "/images/Nintendo.jpg" },
            new Product { Id = 5, Name = "Philips, 7.2 L Air Fryer, Grill Function, 2000 W, Black", Price = 408.00m, ImageUrl = "/images/Airfryer.webp" },
            new Product { Id = 6, Name = "Class Pro 55 Inch 4K Smart LED TV, Black", Price = 530.00m, ImageUrl = "/images/TV.webp" }
        };

        // Simple cart stored in static list (for demo only)
        public static List<Product> Cart = new List<Product>();

        // Show product list on home page
        public IActionResult Index()
        {
            ViewBag.CartCount = Cart.Count;
            return View(Products);
        }

        // Add product to cart by productId (POST)
        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            var product = Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                Cart.Add(product);
            }
            return RedirectToAction("Index");
        }

        // Show items in cart
        public IActionResult CartPage()
        {
            return View(Cart);
        }

        // Show payment form (GET)
        [HttpGet]
        public IActionResult Payment()
        {
            return View(new PaymentViewModel());
        }

        // Process payment form (POST)
        [HttpPost]
        public IActionResult Payment(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // TODO: Add payment processing logic here (save order, send email, etc.)

            Cart.Clear(); // Clear cart on successful payment

            // Redirect to confirmation page
            return RedirectToAction("PaymentConfirmation");
        }

        // Simple confirmation page after payment
        public IActionResult PaymentConfirmation()
        {
            return View();
        }
    }
}
