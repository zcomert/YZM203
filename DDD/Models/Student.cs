namespace DDD.Models;

public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public double GPA { get; set; }

    public override string ToString()
    {
        return $"{StudentId} {Name} {GPA}";
    }
}