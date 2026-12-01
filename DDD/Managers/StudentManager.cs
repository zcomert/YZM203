using DDD.Models;
using DDD.Repositories;

namespace DDD.Managers;

public class StudentManager
{
    private RepositoryContext context;

    public StudentManager()
    {
        context = new RepositoryContext();
    }

    // CRUD
    // Create
    public void Add(Student student)
    {
        context.Students.Add(student);
        context.SaveChanges();
    }

    // Read
    public List<Student> GetAll()
        => context.Students.ToList();
    
    public Student? GetById(int id)
        => context.Students.Where(s=>s.StudentId.Equals(id)).FirstOrDefault();

    // Update
    public void UpdateById(int id, string name, double gpa)
    {
        var student = GetById(id);
        if(student == null)
            throw new ArgumentNullException("Given Id not found!");
        
        student.Name = name;
        student.GPA = gpa;
        context.Students.Update(student);
        context.SaveChanges();
    }

    // Delete
    public Student? RemoveAt(int id)
    {
        var student = GetById(id);
        if(student == null)
            throw new ArgumentNullException("Given Id not found!");
        
        context.Students.Remove(student);
        context.SaveChanges();

        return student;
    }
}