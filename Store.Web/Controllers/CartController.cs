using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Web.Models;
using Store.Web.Services.Contracts;

namespace Store.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index()
        {
            CartViewModel? cartViewModel = await GetCartByUser();

            if(cartViewModel is null)
            {
                ModelState.AddModelError("CartNotFound", "Does not exist a cart yet... Come on Shopping");

                return View("/Views/Cart/CartNotFound.cshtml");
            }

            return View(cartViewModel);
        }

        public async Task<IActionResult> RemoveItem(int id)
        {
            var result = await _cartService.RemoveItemFromCartAsync(id, await GetAccessToken());

            if (result) return RedirectToAction(nameof(Index));

            return View(id);
        }

        private async Task<CartViewModel?> GetCartByUser()
        {
            var cart = await _cartService.GetCartByUserIdAsync(GetUserid(), await GetAccessToken());

            if(cart?.CartHeader is not null)
            {
                foreach (var item in cart?.CartItems)
                    cart.CartHeader.TotalAmount += (item.Product.Price * item.Product.Quantity);
            }

            return cart;
        }

        private string GetUserid() => User.Claims.Where(c => c.Type == "sub")?.FirstOrDefault()?.Value;

        private async Task<string> GetAccessToken() => await HttpContext.GetTokenAsync("access_token");
    }
}
