using HospitalSystem.Interfaces;
using HospitalSystem.Models;

namespace HospitalSystem.Controllers;

public class PatientController : IController<Patient>
{
    private List<Patient> _context;

    public PatientController()
    {
        _context = new List<Patient>();
    }

    public void Add(Patient item)
    {
        if (item.Equals(null))
            throw new Exception("Item can't be null!");
        _context.Add(item);
    }

    public Patient DeleteById(int id)
    {
        var result = GetById(id);
        _context.Remove(result);
        return result;
    }

    public List<Patient> Get()
    {
        return _context;
    }

    public Patient GetById(int id)
    {
        // LiNQ
        var result = _context.Where(item => item.Id.Equals(id)).FirstOrDefault();

        if (result == null)
            throw new Exception($"Given {id} not found!");
        return result;

        /*
        for (int i = 0; i < _context.Count; i++)
        {
            if (_context[i].Equals(id))
                return _context[i];
        }
        throw new Exception($"Given {id} not found!");
        */
    }

    public void Update(int id, Patient item)
    {
        var result = GetById(id);

        if (item.Name != null)
            result.Name = item.Name;
        if (item.Surname != null)
            result.Surname = item.Surname;
        if (item.Phone != null)
            result.Phone = item.Phone;
    }
}
