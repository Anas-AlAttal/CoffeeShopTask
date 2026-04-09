using CoffeShop.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Interfaces
{
    public interface ICupSizePriceStrategy
    {
        decimal GetPriceForSize(decimal basePrice, CupSize size);
    }
}
