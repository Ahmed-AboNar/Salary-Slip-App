using System.ComponentModel.DataAnnotations;
namespace My_Project.BaseClass
{
    public class Base
    {
        private const int MinimumHours = 176;
        private const decimal OverTimeRate = 1.25m;
        private decimal id;
        private string name;
        private decimal loggedHours;
        private decimal wage;
        public decimal Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public decimal LoggedHours { get => loggedHours; set => loggedHours = value; }
        public decimal Wage { get => wage; set => wage = value; }
        public virtual decimal  CalculateNetSalary()
        {
            return CalculateBaseSalary () + ClaculateOverTime();
        }
        public decimal ClaculateOverTime()
        {
            var additionalHours = (loggedHours - MinimumHours) > 0 ? (loggedHours - MinimumHours) : 0;

            var OverTime = (additionalHours * OverTimeRate * wage);
            return OverTime;
        }
        public  decimal CalculateBaseSalary()
        {
            var baseSalary = (LoggedHours * Wage) ;
            return baseSalary;
        }
     
        public override string ToString ()

        {
            return $"\nId:{Id}\n" +
                $"Name:{Name}\n" +
                $"LoggedHours:{LoggedHours} Hour \n" +
                $"Wage:${Wage} \n" +
                $"BaseSalary:${CalculateBaseSalary()}\n" +
                $"overTime:${ClaculateOverTime()}\n";
        }
    }
}
