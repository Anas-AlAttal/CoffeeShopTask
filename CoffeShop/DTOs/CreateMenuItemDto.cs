using CoffeShop.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CoffeShop.DTOs
{
    public class CreateMenuItemDto
    {
        public string Name { get;  set; }
        public decimal Price { get;  set; }
        public int Quantity { get;  set; } = 0;
        public string Description { get;  set; }
        public ItemType Type { get;  set; }
    }
}
