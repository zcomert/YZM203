/*
List<Student> context = new List<Student>();
context.Add(
    new Student()
    {
        StudentId=1,
        Name="Ali",
        GPA=3.5
    }
);*/

// var context = new RepositoryContext();
// context.Students
//     .Add(
//     new Student()
//     {
//         Name = "Eren",
//         GPA = 3
//     });

// context.SaveChanges();
/*
new RepositoryContext()
    .Students
    .ToList()
    .ForEach(s => System.Console.WriteLine(s.ToString()));
    */

using DDD.Managers;
using DDD.Models;

var manager = new StudentManager();
manager.Add(new Student()
{
    Name="Huseyin",
    GPA=2.4
});

foreach (var item in manager.GetAll())
{
    System.Console.WriteLine(item.ToString());
}