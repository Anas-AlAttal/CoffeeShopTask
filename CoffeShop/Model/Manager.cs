using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CoffeShop.Model
{
    public class Manager : Employee
    {

        public Manager(string name, int id, decimal salary) : base(name, id, "Manager", salary)
        { }
             public void AddMenuItem(MenuItem item)
        {

        }
        public void GetFullMenu()
        {

        }
        public void UpdateMenuItem(MenuItem item)
        {

        }
        public void GetEndOfDaySales()
        {

        }

    }
}
