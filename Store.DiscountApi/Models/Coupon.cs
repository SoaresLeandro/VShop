using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VShop.DiscountApi.Models;

public class Coupon
{
    public int CuponId { get; set; }

    [StringLength(30)]
    public string CuponCode { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Discount { get; set; }
}