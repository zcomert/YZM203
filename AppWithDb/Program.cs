using AppWithDb.Models;
using AppWithDb.Repositories;
using AppWithDb.Services;

var _manager = new StudentManager();

System.Console.WriteLine("==Menü==");
System.Console.WriteLine("1. Yeni Kayıt");
System.Console.WriteLine("2. Kayıt Listele");

var choose = int.Parse(Console.ReadLine());

switch (choose)
{
    case 1:
        System.Console.WriteLine("Adınızı giriniz:");
        var name = Console.ReadLine();

        System.Console.WriteLine("GPA giriniz:");
        var gpa = Convert.ToDouble(Console.ReadLine());
       _manager.Add(new Student(){Name=name, GPA=gpa});
        break;
    case 2:
       _manager
        .ReadAll()
        .ForEach(s => System.Console.WriteLine($"{s.Name, -10} {s.GPA,-5}"));
        break;
}


