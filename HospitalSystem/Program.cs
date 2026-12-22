using HospitalSystem.Controllers;
using HospitalSystem.Models;

namespace HospitalSystem
{
    class Program
    {
        public static void Main(string[] args)
        {
            PersonController.Add(new Doctor(1, "Ali", "Demir", "123456789", "Gastro", 150000));
            PersonController.Add(new Patient(2, "Mehmet", "Tepe", "987654321", 1, DateTime.Now));

            Console.WriteLine(PersonController.GetById(1).ToString());
            Console.WriteLine(PersonController.GetById(2).ToString());

            System.Console.WriteLine("LiNQ Gösterim:");
            PersonController.Get().ForEach(item => Console.WriteLine(item.ToString()));
        }
    }
}