namespace AirlineManagement.Interfaces;

public interface IController<T>
{
    // Create - Read - Update - Delete
    // Create
    public void Add(T item);
    // Read
    public T GetById(int id);
    public List<T> Get();
    // Update
    public void Update(int id, T item);
    // Delete
    public T DeleteById(int id);
}
