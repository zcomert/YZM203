using Week12.Entities;
using Week12.Models;
using Week12.Repositories;

namespace Week12.Managers;

public class BakeryManager : IManager<BakeryBatch>
{
    private RepositoryContext _context;

    public BakeryManager()
    {
        _context = new RepositoryContext();
    }

    public void Add(BakeryBatch item)
    {
        _context.Bakeries.Add(item);
        _context.SaveChanges();
    }

    public List<BakeryBatch> GetAll()
    {
        return _context.Bakeries.ToList();
    }

    public BakeryBatch GetById(int id)
    {
        var result = _context.Bakeries.Where(item => item.Id.Equals(id)).FirstOrDefault();
        if (result == null)
            throw new Exception($"Item with given id {id} not found!");
        return result;
    }

}
