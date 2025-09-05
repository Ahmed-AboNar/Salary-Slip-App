using My_Project.Manager;
using My_Project.BaseClass;
using My_Project.Sales;
using My_Project.Maintenance;
using My_Project.Developer;
namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager manager = new Manager(1000,"belal",176,10);
            Maintenance maintenance = new Maintenance(1001, "Mohamed", 182m, 8m);
            Sales sales = new Sales(1002, "Mansy", 176m, 8m, 10000, .05m);
            Console.WriteLine("------------------");
            Developer developer = new Developer(1003, "somaya", 186m, 15m, false);
            Base[] _base =  { manager, maintenance, sales, developer };

            foreach (var _Base in _base )
            {
                Console.WriteLine(_Base);
                Console.WriteLine("------------------");
            }

            Console.ReadLine();

        }
    }
}
