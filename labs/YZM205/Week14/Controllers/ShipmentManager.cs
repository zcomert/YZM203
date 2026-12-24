using Week14.Interfaces;
using Week14.Models;

namespace Week14.Controllers;

public class ShipmentManager<T> : IManager<T> where T : Shipment
{
    private readonly List<T> items;

    public ShipmentManager()
    {
        items = new List<T>();
    }

    public bool Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (items.Any(s => s.TrackingNumber == item.TrackingNumber))
            return false;

        items.Add(item);
        return true;
    }

    public List<T> GetAll()
    {
        return items.OrderBy(s => s.TrackingNumber).ToList();
    }

    public T? GetById(int trackingNumber)
    {
        return items.FirstOrDefault(s => s.TrackingNumber == trackingNumber);
    }

    public bool Remove(int trackingNumber)
    {
        T? item = GetById(trackingNumber);
        return item is not null && items.Remove(item);
    }

    public int Count()
    {
        return items.Count;
    }
}
