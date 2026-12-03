using VShop.DiscountApi.DTOs;
using VShop.DiscountApi.Models;

namespace VShop.DiscountApi.Mappings;

public class CuponProfile
{
    public static CouponDTO MappingCuponToCuponDTO(Coupon cupon)
    {
        return new CouponDTO
        {
            CuponId = cupon.CuponId,
            CuponCode = cupon.CuponCode,
            Discount = cupon.Discount
        };
    }

    public static Coupon MappingCuponDTOToCupon(CouponDTO cuponDTO)
    {
        return new Coupon
        {
            CuponId = cuponDTO.CuponId,
            CuponCode = cuponDTO.CuponCode,
            Discount = cuponDTO.Discount
        };
    }
}