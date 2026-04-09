using CoffeShop.Data.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Model
{
    public class CoffeeShop : IEntity<int>
    {
        public int Id { get ; set; }
        public string ShopName { get; private set; }
        public List<Employee> Employees { get; set; } = new List<Employee>();
        public List<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<Customer> Customers { get; set; } = new List<Customer>();

        public CoffeeShop()
        {
            
        }
        public CoffeeShop(string shopName)
        {
            SetShopName(shopName);
        }

        public void SetShopName(string name)
      {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Shop name cannot be null or empty.");
            }
            ShopName = name;
      }


    }
}
