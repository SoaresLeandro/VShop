using Store.Web.Models;

namespace Store.Web.Services.Contracts;

public interface ICartService
{
    Task<CartViewModel> GetCartByUserIdAsync(string userId, string token);
    Task<CartViewModel> AddItemToCartAsync(CartViewModel cartViewModel, string token);
    Task<CartViewModel> UpdateCartIdAsync(CartViewModel cartViewModel, string token);
    Task<bool> RemoveItemFromCartAsync(int cartId, string token);

    Task<bool> ApplyCuponAsync(CartViewModel cartViewModel, string token);
    Task<bool> RemoveCuponAsync(string userId, string token);
    Task<bool> ClearCartAsync(string userId, string token);

    Task<CartHeaderViewModel> CheckoutAsync(CartHeaderViewModel cartHeaderViewModel, string token);
}