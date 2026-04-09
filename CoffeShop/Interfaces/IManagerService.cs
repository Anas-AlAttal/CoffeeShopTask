using CoffeShop.DTOs;

namespace CoffeShop.Interfaces
{
    public interface IManagerService
    {
        void 
            AddMenuItem(int coffeeShopId, CreateMenuItemDto dto);
        SalesResultDto GetEndOfDaySales();
        List<MenuItemInformationDto> GetFullMenu();
        void UpdateMenuItem(int id, UpdatingMenuItemDto dto);
    }
}