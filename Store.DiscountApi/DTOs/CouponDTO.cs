using System.ComponentModel.DataAnnotations;

namespace VShop.DiscountApi.DTOs;

public class CouponDTO
{
    public int CuponId { get; set; }

    [Required, StringLength(30)]
    public string CuponCode { get; set; }

    [Required]
    public decimal Discount { get; set; }
}