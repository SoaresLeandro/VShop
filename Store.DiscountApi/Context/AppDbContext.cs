using Microsoft.EntityFrameworkCore;
using VShop.DiscountApi.Models;

namespace VShop.DiscountApi.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Coupon> Cupons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Coupon>()
            .HasKey(c => c.CuponId);

        modelBuilder.Entity<Coupon>()
            .HasData(new Coupon
            {
                CuponId = 1,
                CuponCode = "VSHOP_PROMO_10",
                Discount = 10
            });

        modelBuilder.Entity<Coupon>()
        .HasData(new Coupon
        {
            CuponId = 2,
            CuponCode = "VSHOP_PROMO_20",
            Discount = 20
        });
    }
}