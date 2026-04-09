using CoffeShop.Model;
using Microsoft.EntityFrameworkCore;

namespace CoffeShop.Data.Stores.SqlLiteStore
{
    public class ApplicationDbContext : DbContext
    {
        // make it match your project model

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options) { }
       

        public DbSet<CoffeeShop> CoffeeShops { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Employee> Employees { get; set; }  
        public DbSet<Customer> Customers { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);



            
        }
    }
}
