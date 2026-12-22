namespace AirlineManagement.Models;

public abstract class Person
{

    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }

    public string FullName
    {
        get
        {
            return FirstName + " " + LastName;
            // return $"{FirstName} {LastName}";
        }
    }

    protected Person(int id, string firstName, string lastName, string email)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }

    public override string ToString()
    {
        return $"{Id} - {FullName} - {Email}";
    }
}
