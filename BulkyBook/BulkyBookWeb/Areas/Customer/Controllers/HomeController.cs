using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
// Copyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyy
namespace BulkyBookWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly IShoppingCartService _shoppingCartService;

        public HomeController(IProductService productService , IShoppingCartService shoppingCartService)
        {
            _productService = productService;
            _shoppingCartService = shoppingCartService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync(true);
            return View(products);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int productId)
        {
            if (productId == 0 || productId == null) return NotFound();


            var product = await _productService.GetProductByIdAsync(productId, includeCategory:true);

            if (product == null)
            {
                return NotFound();
            }

            ShoppingCart shoppingCart = new()
            {
                Product = product,
                ProductId = productId,
                Count = 1
            };

            return View(shoppingCart);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Details(ShoppingCart shoppingCart)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            if(!ModelState.IsValid)
            {
                shoppingCart.Product = await _productService.GetProductByIdAsync(shoppingCart.ProductId, true);
                return View("Details" , shoppingCart);
            }
            shoppingCart.ApplicationUserId = userId;
            await _shoppingCartService.AddToCartAsync(shoppingCart);
            var count = await _shoppingCartService.GetCartCountAsync(userId);
            await UpdateCartSessionAsync();
            TempData["success"] = "Item Added To Cart !";
            return RedirectToAction("Index");

        }

        private async Task UpdateCartSessionAsync()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var count = await _shoppingCartService.GetCartCountAsync(userId);
         
            if (!string.IsNullOrEmpty(userId))
            {
                HttpContext.Session.SetInt32(SD.SessionCart, count);
            }
        }

    }
}
