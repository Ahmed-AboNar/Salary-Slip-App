using My_Project.BaseClass;
using System.Xml.Linq;
namespace My_Project.Developer
{
    public class Developer:Base
    {
        private decimal commission = .03m;
        private bool taskcompleated;
        public bool Taskcompleated { get => taskcompleated; set => taskcompleated = value; }
        public override decimal CalculateNetSalary()
        {
            return base.CalculateNetSalary()+ CalulateBouns();
        }
        public decimal CalulateBouns()
        {
            var Bouns = Taskcompleated ?base.CalculateNetSalary() * commission : 0;
            return Bouns;
        }
        public Developer(decimal id, string name, decimal loggedHours, decimal wage,bool taskcompleated)
        {
            Id = id;
            Name = name;
            LoggedHours = loggedHours;
            Wage = wage;
            Taskcompleated = taskcompleated;

        }
        public override string ToString()
        {
            return base.ToString() +
                $"Taskcompleated: {Taskcompleated}\n" +
                $"commission: {commission}\n" +
                $"Bouns: {Math.Round(CalulateBouns(), 2)}\n" +
                $"Net Salary: {Math.Round(CalculateNetSalary(), 3)}\n";
        }
    }
}
