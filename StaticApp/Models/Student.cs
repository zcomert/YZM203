namespace StaticApp.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Class { get; set; }

    public Student(int Id, string Name, int Class)
    {
        this.Id = Id;
        this.Name = Name;
        this.Class = Class;
    }

    public override string ToString()
    {
        return $"{Id} {Name} {Class}";
    }
}
