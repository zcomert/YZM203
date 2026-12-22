using HospitalSystem.Interfaces;
using HospitalSystem.Models;

namespace HospitalSystem.Controllers;

public class DoctorController : IController<Doctor>
{
    private List<Doctor> _context;

    public DoctorController()
    {
        _context = new List<Doctor>();
    }

    public void Add(Doctor item)
    {
        if (item.Equals(null))
            throw new Exception("Item can't be null!");
        _context.Add(item);
    }

    public Doctor DeleteById(int id)
    {
        var result = GetById(id);
        _context.Remove(result);
        return result;
    }

    public List<Doctor> Get()
    {
        return _context;
    }

    public Doctor GetById(int id)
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

    public void Update(int id, Doctor item)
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
