using CoffeShop.Data.Stores.SqlLiteStore;
using CoffeShop.DTOs;
using CoffeShop.Enums;
using CoffeShop.Model;
using CoffeShop.Service;
using Microsoft.EntityFrameworkCore;

namespace CoffeShop.Interfaces
{
    public class CashierService : ICashierService
    {
        private readonly ApplicationDbContext _context;

        public CashierService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void CreateOrder(int customerId)
        {
            var customer = _context.Customers.Find(customerId);
            if (customer == null)
                throw new Exception("Customer not found");

            _context.Orders.Add(new Order(customerId));
            _context.SaveChanges();

        }

        public void CreateNewCustomer(string name)
        {
            _context.Customers.Add(new Customer(name));
            _context.SaveChanges();
        }

        public List<MenuDescriptionDto> GetMenu()
        {
            var menu = _context.MenuItems.ToList().Select(mi => new MenuDescriptionDto
            {
                Name = mi.Name,
                Description = mi.Description,
                Price = mi.Price

            }).ToList();
            return menu;
        }

        public void AddItemToOrder(int orderId, int menuItemId, int quantity, CupSize cupSize = CupSize.None)
        {
            if (!_context.Orders.Any(o => o.Id == orderId))
                throw new Exception("Order not found");

            var menuItem = _context.MenuItems.Find(menuItemId);
            if (menuItem == null)
                throw new Exception("Menu item not found");
            if (!IsStockEnough(menuItemId, quantity))
                throw new Exception("Not enough stock for the menu item");

            _context.OrderItems.Add(new OrderItem { OrderId = orderId, MenuItemId = menuItemId, Quantity = quantity, CupSize = cupSize });
            _context.SaveChanges();
        }

        public bool IsStockEnough(int menuItemId, int quantity)
        {
            var menuItem = _context.MenuItems.Find(menuItemId);
            if (menuItem == null)
                throw new Exception("Menu item not found");

            return menuItem.Stocks >= quantity;
        }

        public decimal OrderTotalPrice(int orderId)
        {
            var order = _context.Orders
                .Where(order => order.Id == orderId)
                .Include(i => i.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .ToList();
            if (order.Count() == 0)
                throw new Exception("Order not found");

            return order.Sum(o => o.TotalPrice);
        }

        public void ApplyDiscount()
        {
            //ToDo: Implement discount logic based on customer membership or promotions
        }

        public void CompleteOrder(int orderId)
        {
            var order = _context.Orders
               .Where(order => order.Id == orderId)
               .Include(i => i.OrderItems)
               .ThenInclude(oi => oi.MenuItem)
               .ToList();
            if (order.Count() == 0)
                throw new Exception("Order not found");
            //ToDo: create Event for order completion to update stocks and uplying discounts if needed
            DecreasStocks(order[0].Id);

            order[0].UpdateOrderState(OrderState.Completed);
            _context.Orders.Update(order[0]);
            _context.SaveChanges();
        }

        private void DecreasStocks(int orderId)
        {
            var order = _context.Orders
               .Where(order => order.Id == orderId)
               .Include(i => i.OrderItems)
               .ThenInclude(oi => oi.MenuItem)
               .ToList();
            foreach (var orderItem in order[0].OrderItems)
            {
                var menuItem = _context.MenuItems.Find(orderItem.MenuItemId);
                if (menuItem != null)
                {
                    menuItem.DecreaseStocks(orderItem.Quantity);
                    _context.MenuItems.Update(menuItem);
                }
            }
            _context.SaveChanges();
        }
    }
}
