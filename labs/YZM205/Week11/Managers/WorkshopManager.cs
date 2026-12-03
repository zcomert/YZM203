using Microsoft.EntityFrameworkCore;
using Week11.Models;
using Week11.Repositories;

namespace Week11.Managers;

public class WorkshopManager : IManager
{
    // List<Workshop> context;
    RepositoryContext context;

    public WorkshopManager()
    {
        //context = new List<Workshop>();
        context = new RepositoryContext();
    }

    public void Add(Workshop item)
    {
        context.Workshops.Add(item);
        context.SaveChanges();
    }

    public List<Workshop> DeleteAll()
    {
        /*
        var result = new List<Workshop>();
        // ShallowCopy
        Array.Copy(context.ToArray(), result.ToArray(), context.Count());
        context = new List<Workshop>();*/
        var result = GetAll();
        context.Workshops.ExecuteDelete();
        context.SaveChanges();
        return result;
    }

    public Workshop DeleteByCode(string code)
    {
        var result = GetByCode(code);
        context.Workshops.Remove(result);
        context.SaveChanges();
        return result;
    }

    public List<Workshop> GetAll()
        => context.Workshops.ToList();

    public Workshop GetByCode(string code)
    {
        /*
        for (int i = 0; i < context.Count(); i++)
        {
            if (context[i].Code.Equals(code))
                return context[i];
        }
        throw new NullReferenceException("Item not found!");
        */

        var result = context.Workshops.Where(w => w.Code.Equals(code)).FirstOrDefault();
        if (result == null)
            throw new NullReferenceException("Item not found!");
        return result;
    }

    public void Update(string code, Workshop item)
    {
        var result = GetByCode(code);
        if (item.Title != null)
            result.Title = item.Title;
        if (item.Capacity > 0)
            result.Capacity = item.Capacity;
        context.SaveChanges();
    }
}
