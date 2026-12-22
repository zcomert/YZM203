namespace HospitalSystem.Models;

public class Person
{

    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Phone { get; set; }

    public string FullName
    {
        get
        {
            return Name + " " + Surname;
        }
    }

    public Person(int id, string name, string surname, string phone)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Phone = phone;
    }

    public override string ToString()
    {
        return $"{Id} - {FullName} - {Phone}";
    }
}
