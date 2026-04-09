using CoffeShop.Data.Core;

namespace CoffeShop.Model
{
    public abstract class MenuItem : IEntity<int>
    {
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Stocks { get; private set; } = 0;
        public string Description { get; protected set; }
        public int Id { get; set; }
        public int CoffeeShopId { get; set; }
        public CoffeeShop CoffeeShop { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public MenuItem() { }


        protected MenuItem(string name, decimal price, int stocks, string Description)
        {
            SetName(name);
            SetPrice(price);
            IncreaseStocks(stocks);
            UpdateDescription(Description);
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Menu item name cannot be null or empty.");
            }
            Name = name;
        }
        public void SetPrice(decimal price)
        {
            if (price < 0)
            {
                throw new ArgumentException("Price cannot be negative.");
            }
            Price = price;
        }
        public void IncreaseStocks(int stocks)
        {
            if (stocks < 0)
            {
                throw new ArgumentException("Stocks cannot be negative.");
            }
            Stocks += stocks;
        }

        public void DecreaseStocks(int stocks)
        {
            if (stocks < 0)
            {
                throw new ArgumentException("Stocks cannot be negative.");
            }
            if (Stocks - stocks < 0)
            {
                throw new InvalidOperationException("Not enough stocks available.");
            }
            Stocks -= stocks;
        }
        public void UpdateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description cannot be null or empty.");
            }
            Description = description;
        }


    }
}
