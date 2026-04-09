using CoffeShop.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Data.Stores.SqlLiteStore.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(o => o.Id);

           builder.Property(o => o.State)
                    .IsRequired();

            builder.Property(o => o.CreatedAt)
                    .IsRequired();
           
            
            builder.HasOne(o => o.Customer)
                    .WithMany(c => c.Orders)
                    .HasForeignKey(o => o.CustomerId)
                    .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.CoffeeShop)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CoffeeShopId)
                .OnDelete(DeleteBehavior.Cascade);

               builder.HasMany(o => o.OrderItems)
                        .WithOne(oi => oi.Order)
                        .HasForeignKey(oi => oi.OrderId)
                        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
