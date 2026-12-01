using AppWithDb.Models;
using AppWithDb.Repositories;

namespace AppWithDb.Services;

public class StudentManager
{
    private RepositoryContext _context;
    public StudentManager()
    {
        _context = new RepositoryContext();
    }

    public void Add(Student student)
    {
        _context.Students.Add(student);
        _context.SaveChanges();
    }

    public List<Student> ReadAll()
    {
        return _context.Students.ToList();
    }
}