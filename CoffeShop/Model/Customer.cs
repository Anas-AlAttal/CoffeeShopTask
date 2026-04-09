using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Model
{
    public class Customer
    {
        public string Name { get; private set; }
        public int Id { get; set; }
        public bool IsMember { get; private set; } = false;

        public List<Order> Orders { get; set; } = new List<Order>();

        public int CoffeeShopId { get; set; }
        public CoffeeShop CoffeeShop { get; set; }

        public Customer()
        {
            
        }

        public Customer(string name, bool isMember = false)
        {
            SetName(name);
            IsMember = isMember;


        }
        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Customer name cannot be null or empty.");
            }
            Name = name;
        }

       
        

    }
}
