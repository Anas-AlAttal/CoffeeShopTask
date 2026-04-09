using CoffeShop.DTOs;
using CoffeShop.Enums;

namespace CoffeShop.Service
{
    public interface ICashierService
    {
        void AddItemToOrder(int orderId, int menuItemId, int quantity, CupSize cupSize = CupSize.None);
        void ApplyDiscount();
        void CompleteOrder(int orderId);
        void CreateNewCustomer(string name);
        void CreateOrder(int customerId);
        List<MenuDescriptionDto> GetMenu();
        bool IsStockEnough(int menuItemId, int quantity);
        decimal OrderTotalPrice(int orderId);
    }
}