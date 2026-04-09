using CoffeShop.Data.Stores.SqlLiteStore;
using CoffeShop.Interfaces;
using CoffeShop.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeShop
{
    internal class Program
    {
        public static object MenuItemType { get; private set; }

        static async Task Main(string[] args)
        {

            var servicers = new ServiceCollection();


            servicers.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlite("Data Source=Shop.db");
            });

            //servicers.AddKeyedScoped<IDataStore, DataBaseStore>("1");

            servicers.AddScoped<IManagerService, ManagerService>();


            var provider = servicers.BuildServiceProvider();
            using (var scope = provider.CreateScope())
            {
                var services = scope.ServiceProvider;

                var context = services.GetRequiredService<ApplicationDbContext>();
                await context.Database.MigrateAsync();

                var manager = services.GetRequiredService<IManagerService>();



                var sales = manager.GetEndOfDaySales();
                Console.WriteLine($"Day: {sales.Date},  sales: {sales.TotalSales}, Orders: {sales.TotalOrders}");

            }
        }

    }
}


