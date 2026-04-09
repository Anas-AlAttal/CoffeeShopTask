using CoffeShop.Model;
using Microsoft.EntityFrameworkCore;

namespace CoffeShop.Data.Stores.SqlLiteStore.Configurations
{
    public class CoffeeShopConfiguration : IEntityTypeConfiguration<CoffeeShop>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CoffeeShop> builder)
        {
            builder.ToTable("CoffeeShop");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.ShopName)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(c => c.Employees)
                .WithOne(e => e.CoffeeShop)
                .HasForeignKey(e => e.CoffeeShopId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.MenuItems)
                .WithOne(m => m.CoffeeShop)
                .HasForeignKey(m => m.CoffeeShopId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Orders)
                .WithOne(o => o.CoffeeShop)
                .HasForeignKey(o => o.CoffeeShopId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Customers)
                .WithOne(cu => cu.CoffeeShop)
                .HasForeignKey(cu => cu.CoffeeShopId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
