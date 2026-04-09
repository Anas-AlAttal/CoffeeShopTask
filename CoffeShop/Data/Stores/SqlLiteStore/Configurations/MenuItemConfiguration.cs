using CoffeShop.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Data.Stores.SqlLiteStore.Configurations
{
    public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<MenuItem> builder)
        {
            builder.ToTable("MenuItems");
            builder.HasKey(mi => mi.Id);

            builder.Property(mi => mi.Name)
                    .IsRequired()
                    .HasMaxLength(100);
            
            builder.Property(mi => mi.Price)
                    .IsRequired();
            
            builder.Property(mi => mi.Stocks)
                    .IsRequired();
            
            builder.Property(mi => mi.Description)
                    .IsRequired()
                    .HasMaxLength(500);

            builder.HasDiscriminator<string>("MenuItemType")
                    .HasValue<BakeryItem>("BakeryItem")
                    .HasValue<Beverage>("Beverage");
            builder.HasOne(mi => mi.CoffeeShop)
                    .WithMany(cs => cs.MenuItems)
                    .HasForeignKey(mi => mi.CoffeeShopId)
                    .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(mi => mi.OrderItems)
                    .WithOne(oi => oi.MenuItem)
                    .HasForeignKey(oi => oi.MenuItemId)
                    .OnDelete(DeleteBehavior.Cascade);

        }   
    }
}
