using AirlineManagement.Interfaces;
using AirlineManagement.Models;

namespace AirlineManagement.Controllers;

public static class PersonController
{
    private static List<Person> _context;

    static PersonController()
    {
        _context = new List<Person>();
    }

    public static void Add(Person item)
    {
        if (item == null)
            throw new Exception("Item must be given!");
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
        for (int i = 0; i < _context.Count; i++)
        {
            if (_context[i].Id.Equals(id))
                return _context[i];
        }
        throw new Exception($"Item with id {id} not found!");

        // LiNQ
        /*
        var result = _context.Where(item => item.Id.Equals(id)).FirstOrDefault();
        if (result == null)
            throw new Exception($"Item with id {id} not found!");
        return result;
        */
    }

    public static void Update(int id, Person item)
    {
        var result = GetById(id);
        if (item.FirstName != null)
            result.FirstName = item.FirstName;
        if (item.LastName != null)
            result.LastName = item.LastName;
        if (item.Email != null)
            result.Email = item.Email;
    }
}
