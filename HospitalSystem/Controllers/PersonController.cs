using HospitalSystem.Interfaces;
using HospitalSystem.Models;

namespace HospitalSystem.Controllers;

public static class PersonController
{
    private static List<Person> _context;

    static PersonController()
    {
        _context = new List<Person>();
    }

    public static void Add(Person item)
    {
        if (item.Equals(null))
            throw new Exception("Item can't be null!");
        _context.Add(item);
    }

    public static Person DeleteById(int id)
    {
        var result = GetById(id);
        _context.Remove(result);
        return result;
    }

    public static List<Person> Get()
    {
        return _context;
    }

    public static Person GetById(int id)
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

    public static void Update(int id, Person item)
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
