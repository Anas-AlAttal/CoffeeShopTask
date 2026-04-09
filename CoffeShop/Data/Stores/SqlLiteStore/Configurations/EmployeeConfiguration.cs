using CoffeShop.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Data.Stores.SqlLiteStore.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Employee> builder)
        {
           builder.ToTable("Employees");
           builder.HasKey(e => e.Id);

           builder.Property(e => e.Name)
                   .IsRequired()
                   .HasMaxLength(100);

           builder.Property(e => e.Position)
                   .IsRequired()
                   .HasMaxLength(50);

          builder.Property(e => e.StartDate)
                   .IsRequired();

             builder.Property(e => e.Salary)
                .IsRequired();

            builder.HasOne(e => e.CoffeeShop)
                .WithMany(c => c.Employees)
                .HasForeignKey(e => e.CoffeeShopId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasDiscriminator<string>("EmployeeType")
                .HasValue<Cashier>("Cashier")
                .HasValue<Manager>("Manager");

        }
    }
}
