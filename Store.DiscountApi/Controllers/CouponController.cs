using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VShop.DiscountApi.DTOs;
using VShop.DiscountApi.Repositories.Interfaces;

namespace Store.DiscountApi.Controllers;

[ApiController]
[Route("api/{controller}")]
public class CouponController : ControllerBase
{
    private readonly ICouponRepository _cuponRepository;

    public CouponController(ICouponRepository cuponRepository)
    {
        _cuponRepository = cuponRepository;
    }

    [HttpGet("{couponCode}")]
    [Authorize]
    public async Task<ActionResult<CouponDTO>> GetDiscountCuponByCode(string couponCode)
    {
        var coupon = await _cuponRepository.GetCuponByCodeAsync(couponCode);

        if (coupon is null) return NotFound($"Coupon Code: {couponCode} not found");

        return Ok(coupon);
    }
}