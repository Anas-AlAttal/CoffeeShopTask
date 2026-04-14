namespace CoffeShop.Model
{
    public abstract class Employee
    {
        public string Name { get; private set; }
        public int Id { get; set; }
        public string Position { get; private set; }
        public DateTime StartDate { get; private set; }
        public decimal Salary { get; private set; }

        public int CoffeeShopId { get; set; }
        public CoffeeShop CoffeeShop { get; set; }

        protected Employee()
        {
            
        }
        protected Employee(string name, int id, string position, decimal salary)
        {
            SetName(name);
            Id = id;
            Position = position;
            StartDate = DateTime.Now;
            SetSalary(salary);
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Employee name cannot be null or empty.");
            }
            Name = name;
        }

        public void SetSalary(decimal salary)
        {
            if (salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }
            Salary = salary;
        }
    }
}
