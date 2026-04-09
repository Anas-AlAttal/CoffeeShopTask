using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Model
{
    public class Beverage : MenuItem
    {

        public Beverage(string name, decimal price, int stocks, string description) : base(name, price, stocks, description)
        {
        }

        

        
    }
}