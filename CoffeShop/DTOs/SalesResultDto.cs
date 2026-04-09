using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.DTOs
{
    public class SalesResultDto
    {
        public DateTime Date { get; set; }
        public decimal TotalSales { get; set; }
        public int TotalOrders { get; set; }
    }
}
