using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.DTOs
{
     public  class MenuItemInformationDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stocks { get; set; }

    }
}
