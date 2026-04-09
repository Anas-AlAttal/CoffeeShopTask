using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Model
{
    public class Cashier : Employee
    {
        public Cashier(string name, int id, decimal salary) : base(name, id, "Cashier", salary)
        {
        }

       
    }
}
