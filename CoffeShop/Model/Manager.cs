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
      

    }
}
