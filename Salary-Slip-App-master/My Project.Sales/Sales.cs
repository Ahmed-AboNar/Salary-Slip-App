using My_Project.BaseClass;
using System.Xml.Linq;

namespace My_Project.Sales
{
    public class Sales :Base
    {

        private decimal commission;
        private decimal _Sales;
        public decimal calculateBouns()
        {
            return commission*_Sales;
        }

        public override decimal CalculateNetSalary()
        {
            return base.CalculateNetSalary() + calculateBouns();
        }
        public Sales(decimal id, string name, decimal loggedHours, decimal wage, decimal Sales, decimal Commission)
        {
            Id = id;
            Name = name;
            LoggedHours = loggedHours;
            Wage = wage;
            _Sales = Sales;
            commission = Commission;

        }
        public override string ToString()
        {
            return base.ToString() +
                $"Sales: {Math.Round(_Sales, 3)}\n" +
                $"commission: {commission}\n" +
                $"Bouns: {Math.Round(calculateBouns(), 2)}\n" +
                $"Net Salary: {Math.Round(CalculateNetSalary(), 3)}\n";
        }
    }
}
