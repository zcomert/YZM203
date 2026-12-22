namespace AirlineManagement.Models;

public class Passenger : Person
{
    public string PassportNumber { private get; set; }

    public Passenger(int id, string firstName, string lastName, string email, string passportNumber)
    : base(id, firstName, lastName, email)
    {
        PassportNumber = passportNumber;
    }


    public override string ToString()
    {
        return base.ToString()
        + $"{PassportNumber}";
    }
}
