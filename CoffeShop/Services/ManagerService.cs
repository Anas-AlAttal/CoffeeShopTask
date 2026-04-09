using CoffeShop.Data.Stores.SqlLiteStore;
using CoffeShop.DTOs;
using CoffeShop.Enums;
using CoffeShop.Interfaces;
using CoffeShop.Model;
using Microsoft.EntityFrameworkCore;

namespace CoffeShop.Service
{
    public class ManagerService : IManagerService
    {
        private readonly ApplicationDbContext _context;

        public ManagerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddMenuItem(int coffeeShopId, CreateMenuItemDto dto)
        {
            var item = _context.MenuItems.FirstOrDefault(i => i.Name == dto.Name);
            if (item != null)
                throw new Exception("Menu item with the same name already exists");

            switch (dto.Type)
            {
                case ItemType.Beverage:
                    item = new Beverage(dto.Name, dto.Price, dto.Quantity, dto.Description);
                    break;
                case ItemType.BakeryItem:
                    item = new BakeryItem(dto.Name, dto.Price, dto.Quantity, dto.Description);
                    break;
                default:
                    throw new Exception("Invalid menu item type");
            }
            var coffeeShop = _context.CoffeeShops.FirstOrDefault(cs => cs.Id == coffeeShopId);
            if (coffeeShop == null)
                throw new Exception("Coffee shop not found");

            item.CoffeeShopId = coffeeShop.Id;
            _context.MenuItems.Add(item);
            _context.SaveChanges();
        }
        public List<MenuItemInformationDto> GetFullMenu()
        {
            var menuItems = _context.MenuItems.ToList();

            return menuItems.Select(item => new MenuItemInformationDto
            {
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                Stocks = item.Stocks
            }).ToList();
        }

        public void UpdateMenuItem(int id, UpdatingMenuItemDto dto)
        {
            var item = _context.MenuItems.FirstOrDefault(item => item.Id == id);
            if (item == null)
                throw new Exception("Menu item not found");
            if (!string.IsNullOrWhiteSpace(dto.Name))
                item.SetName(dto.Name);
            if (!string.IsNullOrWhiteSpace(dto.Description))
                item.UpdateDescription(dto.Description);
            if (dto.Price > 0)
                item.SetPrice(dto.Price);
            if (dto.Stocks > 0)
                item.IncreaseStocks(dto.Stocks);

            _context.Update(item);
            _context.SaveChanges();

        }

        public SalesResultDto GetEndOfDaySales()
        {
            var orders = _context.Orders
                .Where(order => order.CreatedAt.Date == DateTime.Now.Date)
                .Include(i=>i.OrderItems)
                .ThenInclude(oi=>oi.MenuItem)
                .ToList();
            var totalSales = orders.Sum(order => order.TotalPrice);
            var totalOrders = orders.Count;

            return new SalesResultDto
            {
                Date = DateTime.Now.Date,
                TotalSales = totalSales,
                TotalOrders = totalOrders

            };
        }
    }
}
