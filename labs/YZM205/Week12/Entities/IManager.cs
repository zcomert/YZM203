namespace Week12.Entities;

public interface IManager<T> where T : class
{
    public void Add(T item);
    public List<T> GetAll();
    public T GetById(int id);
}
