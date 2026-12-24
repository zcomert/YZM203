using Week14.Models;

namespace Week14.Interfaces;

public interface IManager<T> where T : Shipment
{
    bool Add(T item);
    List<T> GetAll();
    T? GetById(int trackingNumber);
    bool Remove(int trackingNumber);
    int Count();
}
