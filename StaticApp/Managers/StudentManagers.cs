using StaticApp.Models;

namespace StaticApp.Managers;

public static class StudentManagers
{
    private static List<Student> _students;

    static StudentManagers()
    {
        _students = new List<Student>();
    }

    public static void Add(Student item)
    {
        _students.Add(item);
    }

    public static Student GetById(int id)
    {
        for (int i = 0; i < _students.Count; i++)
        {
            if (_students[i].Id.Equals(id))
                return _students[i];
        }
        throw new ArgumentOutOfRangeException($"Given id {id} not found!");
    }
}
