using My_Project.BaseClass;
namespace My_Project.Maintenance
{
    public class Maintenance :Base
    {
        public Maintenance(decimal id, string name, decimal loggedHours, decimal wage)
        {
            Id = id;
            Name = name;
            LoggedHours = loggedHours;
            Wage = wage;

        }
        public const decimal HadrdShipRate = 100m;
        public override decimal CalculateNetSalary()
        {
            return base.CalculateNetSalary() + HadrdShipRate;
        }
        public override string ToString()
        {
            return base.ToString()+
                $"HadrdShip:{HadrdShipRate}\n"+
                $"Net Salary: {Math.Round(CalculateNetSalary(), 3)}\n";
        }

    }
}
