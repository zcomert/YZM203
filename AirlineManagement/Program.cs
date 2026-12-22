using AirlineManagement.Controllers;
using AirlineManagement.Models;

namespace AirlineManagement
{
    class Program
    {
        public static void Main(string[] args)
        {
            PersonController.Add(new Passenger(1, "Ali", "Tepe", "ali@mail.com", "123456789"));
            PersonController.Add(new Employee(2, "Mehmet", "Dag", "m.dag@mail.com", 1, 150000));

            Console.WriteLine(PersonController.GetById(1).ToString());
            Console.WriteLine(PersonController.GetById(2).ToString());

            Console.WriteLine("LiNQ Gösterim:");
            PersonController.Get().ForEach(item => Console.WriteLine(item.ToString()));
        }
    }
}