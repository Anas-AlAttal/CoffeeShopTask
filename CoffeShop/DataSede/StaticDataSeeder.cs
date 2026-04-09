using CoffeShop.Data.Stores.SqlLiteStore;
using CoffeShop.Enums;
using CoffeShop.Interfaces;
using CoffeShop.Model;
using CoffeShop.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CoffeShop.DataSede
{
    public static class StaticDataSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Ensure database exists
            context.Database.EnsureCreated();

            // 1️⃣ Seed CoffeeShop
            if (!context.CoffeeShops.Any())
            {
                var shop = new CoffeeShop("My Coffee Shop");
                context.CoffeeShops.Add(shop);
                context.SaveChanges(); // shop.Id assigned
            }
            var coffeeShop = context.CoffeeShops.First();

            // 2️⃣ Seed MenuItems
            if (!context.MenuItems.Any())
            {
                var espresso = new Beverage("Espresso", 2.5m, 50, "Strong coffee shot") { CoffeeShop = coffeeShop };
                var latte = new Beverage("Latte", 3.5m, 50, "Coffee with steamed milk") { CoffeeShop = coffeeShop };
                var croissant = new BakeryItem("Croissant", 2.0m, 30, "Flaky buttery pastry") { CoffeeShop = coffeeShop };
                var muffin = new BakeryItem("Muffin", 2.5m, 30, "Sweet baked treat") { CoffeeShop = coffeeShop };

                context.MenuItems.AddRange(espresso, latte, croissant, muffin);
                context.SaveChanges(); // IDs assigned
            }

            // 3️⃣ Seed Customers
            if (!context.Customers.Any())
            {
                var alice = new Customer("Alice", true) { CoffeeShop = coffeeShop };
                var bob = new Customer("Bob", false) { CoffeeShop = coffeeShop };
                context.Customers.AddRange(alice, bob);
                context.SaveChanges();
            }
            var customer1 = context.Customers.First();

            // 4️⃣ Seed Employees
            if (!context.Employees.Any())
            {
                var manager = new Manager("John Doe", 1, 2500m) { CoffeeShop = coffeeShop };
                var cashier = new Cashier("Jane Smith", 2, 1500m) { CoffeeShop = coffeeShop };
                context.Employees.AddRange(manager, cashier);
                context.SaveChanges();
            }

            // 5️⃣ Seed Orders + OrderItems
            if (!context.Orders.Any())
            {
                // Get MenuItems
                var espresso = context.MenuItems.OfType<Beverage>().First(x => x.Name == "Espresso");
                var croissant = context.MenuItems.OfType<BakeryItem>().First(x => x.Name == "Croissant");

                // Create order
                var order = new Order(customer1.Id) { Customer = customer1, CoffeeShop = coffeeShop };

                // Add order items (navigation properties set, EF handles FK)
                order.OrderItems.Add(new OrderItem { MenuItem = espresso, Quantity = 2, CupSize = CupSize.Medium });
                order.OrderItems.Add(new OrderItem { MenuItem = croissant, Quantity = 1, CupSize = CupSize.None });

                context.Orders.Add(order);
                context.SaveChanges(); // saves order + order items
            }
        }
    }
}