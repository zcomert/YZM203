namespace HospitalSystem.Models;

public class Doctor : Person
{

    public string Specialization { get; set; }
    public double Salary { get; set; }

    public Doctor(int id, string name, string surname, string phone,
    string specialization, double salary)
    : this(id, name, surname, phone)
    {
        Specialization = specialization;
        Salary = salary;
    }

    public Doctor(int id, string name, string surname, string phone)
    : base(id, name, surname, phone)
    {
    }

    public override string ToString()
    {
        return base.ToString() + $" - {Specialization} - {Salary}";
    }
}
