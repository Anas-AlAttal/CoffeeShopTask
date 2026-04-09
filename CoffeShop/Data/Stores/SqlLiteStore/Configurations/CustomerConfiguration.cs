using CoffeShop.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Data.Stores.SqlLiteStore.Configurations
{
    public class CustomerConfiguration :IEntityTypeConfiguration<Customer>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Model.Customer> builder)
        {

            builder.ToTable("Customers");
                builder.HasKey(c => c.Id);
    
                builder.Property(c => c.Name)
                        .IsRequired()
                        .HasMaxLength(100);

            builder.Property(c => c.IsMember)
                        .IsRequired();

            builder.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.CoffeeShop)
                .WithMany(cs => cs.Customers)
                .HasForeignKey(c => c.CoffeeShopId)
                .OnDelete(DeleteBehavior.Cascade);


        }   
    }
}
