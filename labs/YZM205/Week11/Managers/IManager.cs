using Week11.Models;

namespace Week11.Managers;

public interface IManager
{
    // CRUD
    // Create
    public void Add(Workshop item);
    // Read
    public List<Workshop> GetAll();
    public Workshop GetByCode(string code);
    // Update
    public void Update(string code, Workshop item);
    // Delete
    public List<Workshop> DeleteAll();
    public Workshop DeleteByCode(string code);
}
