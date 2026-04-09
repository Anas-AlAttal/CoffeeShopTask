using CoffeShop.Enums;
using CoffeShop.Interfaces;
using CoffeShop.Strategy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CoffeShop.Model
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; private set; } = DateTime.Now;
        public OrderState State { get; private set; }= OrderState.Pending;

        public List<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();

        public int CustomerId { get; private set; }
        public Customer Customer { get; set; }  

        public int CoffeeShopId { get; set; }
        public CoffeeShop CoffeeShop { get; set; }


        //ToDo: Add OrderStatus enum and property to track order status (e.g., Pending, Completed, Cancelled)
        //ToDo: Make the calculate method take the interface as parameter and move it to service layer
        //ToDo: Add a method to apply discounts based on customer membership or promotions
        public decimal TotalPrice { get => CalculateTotalPrice(new CupSizePriceDefaultStrategy()); }

        public Order() { }
        public Order(int customerId)
        {
            CustomerId = customerId;
        }

        public void AddItemToOrder(int menuItemId, int quantity, CupSize cupSize = CupSize.None)
        {
            OrderItems.Add(new OrderItem { OrderId = Id, MenuItemId = menuItemId, Quantity = quantity, CupSize = cupSize }); 
        }

        //ToDo: make services for Order and move this method there
        public decimal CalculateTotalPrice(ICupSizePriceStrategy cupSizePriceStrategy)
        {
            decimal total = 0;
            foreach (var orderItem in OrderItems)
            {
                decimal itemPrice = orderItem.MenuItem.Price;
                itemPrice = cupSizePriceStrategy.GetPriceForSize(itemPrice, orderItem.CupSize);
                total += itemPrice * orderItem.Quantity;
            }
            return total;
        }
        //ToDo: Add methods to (calculate subtotal,remove item, apply discount)
        public void RemoveItemFromOrder(MenuItem item)
        {
            OrderItems.RemoveAll(oi => oi.MenuItem == item);
        }
        
        public void UpdateOrderState(OrderState newState)
        {
            State = newState;
        }

    }
}
