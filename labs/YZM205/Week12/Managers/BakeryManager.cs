using Week12.Entities;
using Week12.Models;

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
        throw new NotImplementedException();
    }

    public List<BakeryBatch> GetAll()
    {
        throw new NotImplementedException();
    }

    public BakeryBatch GetById(int id)
    {
        throw new NotImplementedException();
    }
}
