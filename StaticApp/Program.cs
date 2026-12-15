using StaticApp.Managers;
using StaticApp.Models;

namespace StaticApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            StudentManagers.Add(new Student(2, "Mehmet", 1));
            // Console.WriteLine(StudentManagers.GetById(1).ToString());
            Console.WriteLine(StudentManagers.GetById(2).ToString());
        }
    }
}