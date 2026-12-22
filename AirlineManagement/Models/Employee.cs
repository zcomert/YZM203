namespace AirlineManagement.Models;

public class Employee : Person
{
    private double _salary;

    public Employee(int id, string firstName, string lastName, string email, int employeeId, double salary)
    : this(id, firstName, lastName, email)
    {
        EmployeeId = employeeId;
        Salary = salary;
    }

    private Employee(int id, string firstName, string lastName, string email)
    : base(id, firstName, lastName, email)
    {
    }

    public int EmployeeId { get; set; }
    public double Salary
    {
        private get { return _salary; }
        set { _salary = value; }
    }

    public override string ToString()
    {
        return base.ToString()
        + $" - {EmployeeId} - {Salary}";
    }
}
