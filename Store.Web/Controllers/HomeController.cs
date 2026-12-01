using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Web.Models;
using Store.Web.Services.Contracts;
using System.Diagnostics;

namespace Store.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;
    private readonly ICartService _cartService;

    public HomeController(IProductService productService, ICartService cartService)
    {
        _productService = productService;
        _cartService = cartService;
    }

    //[Authorize]
    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProducts(string.Empty);

        if (products is null) return View("Error");

        return View(products);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> ProductDetails(int id)
    {
        var token = await HttpContext.GetTokenAsync("access_token");

        var product = await _productService.GetProductById(id, token);

        if (product is null) return View("Error");

        return View(product);
    }

    [HttpPost]
    [ActionName("ProductDetails")]
    [Authorize]
    public async Task<IActionResult> ProductDetails(ProductViewModel productViewModel)
    {
        var token = await HttpContext.GetTokenAsync("access_token");

        CartViewModel cartViewModel = new ()
        {
            CartHeader = new ()
            {
                UserId = User.Claims.Where(u => u.Type == "sub")?.FirstOrDefault()?.Value
            }
        };

        CartItemViewModel cartItemViewModel = new()
        {
            Quantity = productViewModel.Quantity,
            ProductId = productViewModel.Id,
            Product = await _productService.GetProductById(productViewModel.Id, token)
        };

        List<CartItemViewModel> cartItensViewModel = new List<CartItemViewModel>();
        cartItensViewModel.Add(cartItemViewModel);
        cartViewModel.CartItems = cartItensViewModel;

        var retorno = await _cartService.AddItemToCartAsync(cartViewModel, token);

        if (retorno is null) return View(productViewModel);

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [Authorize]
    public async Task<ActionResult> Login()
    {
        var acessToken = await HttpContext.GetTokenAsync("access_token");

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Logout()
    {
        return SignOut("Cookies", "oidc");
    }
}