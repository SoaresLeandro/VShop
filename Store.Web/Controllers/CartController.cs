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
        private readonly ICouponService _couponService;

        public CartController(ICartService cartService, ICouponService couponService)
        {
            _cartService = cartService;
            _couponService = couponService;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            CartViewModel? cartViewModel = await GetCartByUser();

            return View(cartViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CartViewModel cartViewModel)
        {
            if(ModelState.IsValid)
            {
                var result = await _cartService.CheckoutAsync(cartViewModel.CartHeader, await GetAccessToken());

                if (result is not null) return RedirectToAction(nameof(CheckoutCompleted));
            }
            return View(cartViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> CheckoutCompleted()
        {
            return View();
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

        [HttpPost]
        public async Task<IActionResult> ApplyCoupon(CartViewModel cartViewModel)
        {
            if(ModelState.IsValid)
            {
                var result = await _cartService.ApplyCuponAsync(cartViewModel, await GetAccessToken());

                if (result) return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCoupon()
        {            
            bool result = await _cartService.RemoveCuponAsync(GetUserid(), await GetAccessToken());

            if (result) 
                return RedirectToAction(nameof(Index));

            return View();
        }

        private async Task<CartViewModel?> GetCartByUser()
        {
            var cart = await _cartService.GetCartByUserIdAsync(GetUserid(), await GetAccessToken());

            if(cart?.CartHeader is not null)
            {
                if(!string.IsNullOrEmpty(cart.CartHeader.CuponCode))
                {
                    var coupon = await _couponService.GetDiscountCoupon(cart.CartHeader.CuponCode, await GetAccessToken());

                    if (coupon?.CuponCode is not null)
                        cart.CartHeader.Discount = coupon.Discount;
                }

                foreach (var item in cart?.CartItems)
                    cart.CartHeader.TotalAmount += (item.Product.Price * item.Quantity);

                cart.CartHeader.TotalAmount = cart.CartHeader.TotalAmount -
                                             (cart.CartHeader.TotalAmount *
                                              cart.CartHeader.Discount) / 100;
            }

            return cart;
        }

        private string GetUserid() => User.Claims.Where(c => c.Type == "sub")?.FirstOrDefault()?.Value;

        private async Task<string> GetAccessToken() => await HttpContext.GetTokenAsync("access_token");
    }
}
