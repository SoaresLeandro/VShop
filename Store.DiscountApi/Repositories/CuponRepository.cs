using Microsoft.EntityFrameworkCore;
using VShop.DiscountApi.Context;
using VShop.DiscountApi.DTOs;
using VShop.DiscountApi.Mappings;
using VShop.DiscountApi.Repositories.Interfaces;

namespace VShop.DiscountApi.Repositories;

public class CouponRepository : ICouponRepository
{
    private readonly AppDbContext _appDbContext;

    public CouponRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<CouponDTO> GetCuponByCodeAsync(string cuponCode)
    {
        var cupon = await _appDbContext.Cupons.FirstOrDefaultAsync(c => c.CuponCode == cuponCode);

        return CuponProfile.MappingCuponToCuponDTO(cupon);
    }
}