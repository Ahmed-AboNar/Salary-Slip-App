using My_Project.BaseClass;
namespace My_Project.Manager
{
    public class Manager :Base
    {
        public Manager(decimal _id,string _name , decimal _loggedHours, decimal _wage)
        {
            Id = _id;
            Name = _name;
            LoggedHours = _loggedHours;
            Wage = _wage;
        }
        private const decimal AllowanceRate = .05m;
        public override decimal CalculateNetSalary()
        {
            return base.CalculateNetSalary() + Allowance();
        }
        public decimal Allowance ()
        {
            return base.CalculateNetSalary() *AllowanceRate;
        }
        public override string ToString()
        {
            return base.ToString() +
                $"Allowance: {Math.Round(Allowance(),2)}\n" +
                $"Net Salary: {Math.Round(CalculateNetSalary(), 3)}\n";
        }
    }
}
