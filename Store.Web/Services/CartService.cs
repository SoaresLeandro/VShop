using Store.Web.Models;
using Store.Web.Services.Contracts;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Store.Web.Services;

public class CartService : ICartService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly JsonSerializerOptions? _jsonOptions;
    private const string apiEndpoint = "/api/cart";
    private CartViewModel cartViewModel = new CartViewModel();
    private CartHeaderViewModel cartHeaderViewModel = new CartHeaderViewModel();

    public CartService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _jsonOptions = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    }

    public async Task<CartViewModel> GetCartByUserIdAsync(string userId, string token)
    {
        var client = _httpClientFactory.CreateClient("CartApi");
        PutTokenInHeaderAuthorization(token, client);

        using (var response = await client.GetAsync($"{apiEndpoint}/getcart/{userId}"))
        {
            if(response.IsSuccessStatusCode)
            {
                var resposta = await response.Content.ReadAsStreamAsync();

                cartViewModel = await JsonSerializer.DeserializeAsync<CartViewModel>(resposta, _jsonOptions);
            }
            else
            {
                return null;
            }
        }

        return cartViewModel;
    }

    public async Task<CartViewModel> AddItemToCartAsync(CartViewModel cartViewModel, string token)
    {
        var client = _httpClientFactory.CreateClient("CartApi");
        PutTokenInHeaderAuthorization(token, client);

        StringContent content = new StringContent(JsonSerializer.Serialize(cartViewModel), 
                                                  Encoding.UTF8, "application/json");

        using (var response = await client.PostAsync($"{apiEndpoint}/addcart/", content))
        {
            if (response.IsSuccessStatusCode)
            {
                var resposta = await response.Content.ReadAsStreamAsync();

                cartViewModel = await JsonSerializer.DeserializeAsync<CartViewModel>(resposta, _jsonOptions);
            }
            else
            {
                return null;
            }
        }

        return cartViewModel;
    }

    public async Task<CartViewModel> UpdateCartIdAsync(CartViewModel cartViewModel, string token)
    {
        var client = _httpClientFactory.CreateClient("CartApi");
        PutTokenInHeaderAuthorization(token, client);

        CartViewModel cartUpdated = new CartViewModel();

        using (var response = await client.PutAsJsonAsync($"{apiEndpoint}/updatecart/", cartViewModel))
        {
            if (response.IsSuccessStatusCode)
            {
                var resposta = await response.Content.ReadAsStreamAsync();

                cartUpdated = await JsonSerializer.DeserializeAsync<CartViewModel>(resposta, _jsonOptions);
            }
            else
            {
                return null;
            }
        }

        return cartUpdated;
    }

    public async Task<bool> RemoveItemFromCartAsync(int cartId, string token)
    {
        var client = _httpClientFactory.CreateClient("CartApi");
        PutTokenInHeaderAuthorization(token, client);

        CartViewModel cartUpdated = new CartViewModel();

        using (var response = await client.DeleteAsync($"{apiEndpoint}/deletecart/{cartId}"))
            return response.IsSuccessStatusCode;
    }

    public async Task<bool> ClearCartAsync(string userId, string token)
    {
        throw new NotImplementedException();
    }    

    public async Task<bool> ApplyCuponAsync(CartViewModel cartViewModel, string token)
    {
        var client = _httpClientFactory.CreateClient("CartApi");

        PutTokenInHeaderAuthorization(token, client);

        using(var response = await client.PostAsJsonAsync($"{apiEndpoint}/applycoupon/", cartViewModel))
            return response.IsSuccessStatusCode;
    }

    public async Task<bool> RemoveCuponAsync(string userId, string token)
    {
        var client = _httpClientFactory.CreateClient("CartApi");

        PutTokenInHeaderAuthorization(token, client);

        using (var response = await client.DeleteAsync($"{apiEndpoint}/deletecoupon/{userId}"))
            return response.IsSuccessStatusCode;
    }

    public async Task<CartHeaderViewModel> CheckoutAsync(CartHeaderViewModel cartHeaderViewModel, string token)
    {
        var client = _httpClientFactory.CreateClient("CartApi");
        PutTokenInHeaderAuthorization(token, client);

        using(var result = await client.PostAsJsonAsync($"{apiEndpoint}/checkout", cartHeaderViewModel))
        {
            if(result.IsSuccessStatusCode)
            {
                var response = await result.Content.ReadAsStreamAsync();

                cartHeaderViewModel = await JsonSerializer.DeserializeAsync<CartHeaderViewModel>(response, _jsonOptions);
            }
            else
            {
                return null;
            }
        }

        return cartHeaderViewModel;
    }

    private static void PutTokenInHeaderAuthorization(string token, HttpClient client) =>
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);    
}