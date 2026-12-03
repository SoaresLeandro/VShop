using Store.Web.Models;

namespace Store.Web.Services.Contracts;

public interface ICouponService
{
    Task<CouponViewModel> GetDiscountCoupon(string cuponCode, string token);
}