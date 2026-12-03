using Store.Web.Models;
using Store.Web.Services.Contracts;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Store.Web.Services;

public class CouponService : ICouponService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly JsonSerializerOptions _jsonSerializerOptions;
    private const string _apiEndpoint = "api/Coupon";
    private CouponViewModel _couponViewModel = new CouponViewModel();

    public CouponService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _jsonSerializerOptions = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    }

    public async Task<CouponViewModel> GetDiscountCoupon(string couponCode, string token)
    {
        var client = _httpClientFactory.CreateClient("DiscountApi");
        PutTokenInHeaderAuthorization(token, client);

        using (var response = await client.GetAsync($"{_apiEndpoint}/{couponCode}"))
        {
            if(response.IsSuccessStatusCode)
            {
                var apiResponse = await response.Content.ReadAsStreamAsync();

                _couponViewModel = await JsonSerializer.DeserializeAsync<CouponViewModel>(apiResponse, _jsonSerializerOptions);
            }else
            {
                return null;
            }
        }

        return _couponViewModel;
    }

    private static void PutTokenInHeaderAuthorization(string token, HttpClient client) =>
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
}