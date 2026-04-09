using CoffeShop.Data.Core;
using CoffeShop.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Model
{
    public class OrderItem : IEntity<int>
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; }
        public int Quantity { get; set; }
        public CupSize CupSize { get; set; }

        public OrderItem() { }
    }
}
