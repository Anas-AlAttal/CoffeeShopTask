using CoffeShop.Enums;
using CoffeShop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Strategy
{
    public class CupSizePriceDefaultStrategy : ICupSizePriceStrategy
    {
        public decimal GetPriceForSize(decimal basePrice, CupSize size)
        {
            switch (size)
            {
                case CupSize.Small:
                    return basePrice * 1.0m;
                case CupSize.Medium:
                    return basePrice * 1.5m;
                case CupSize.Large:
                    return basePrice * 2.0m;
                default:
                    return basePrice;
            }
        }
    }
}
