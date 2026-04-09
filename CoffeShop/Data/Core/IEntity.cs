using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeShop.Data.Core
{
    public interface IEntity<TKey>
    {
        TKey Id { get; set; }
    }
}
