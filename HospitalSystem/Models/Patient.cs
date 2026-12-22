namespace HospitalSystem.Models;

public class Patient : Person
{
    public int PatientNumber { get; set; }
    public DateTime DateOfBirth { get; set; }

    public Patient(int id, string name, string surname, string phone,
    int patientNumber, DateTime dateOfBirth)
        : base(id, name, surname, phone)
    {
        this.DateOfBirth = dateOfBirth;
        this.PatientNumber = patientNumber;
    }

    public override string ToString()
    {
        return base.ToString()
        + $"{PatientNumber} - {DateOfBirth}";
    }
}
