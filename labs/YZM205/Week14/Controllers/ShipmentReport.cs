using Week14.Interfaces;
using Week14.Models;

namespace Week14.Controllers;

public static class ShipmentReport
{
    public static bool DeliverShipment<T>(IManager<T> manager, int trackingNumber)
        where T : Shipment
    {
        T? shipment = manager.GetById(trackingNumber);
        return shipment is not null && shipment.Deliver();
    }

    public static List<T> GetDeliveredShipments<T>(IManager<T> manager)
        where T : Shipment
    {
        return manager.GetAll().Where(s => s.IsDelivered).ToList();
    }

    public static List<T> GetPendingShipments<T>(IManager<T> manager)
        where T : Shipment
    {
        return manager.GetAll().Where(s => !s.IsDelivered).ToList();
    }

    public static List<T> GetShipmentsByWeight<T>(IManager<T> manager, decimal minimumWeight)
        where T : Shipment
    {
        return manager.GetAll()
            .Where(s => s.Weight >= minimumWeight)
            .OrderByDescending(s => s.Weight)
            .ToList();
    }

    public static decimal CalculateTotalWeight<T>(IManager<T> manager)
        where T : Shipment
    {
        return manager.GetAll().Sum(s => s.Weight);
    }

    public static decimal CalculateTotalFee<T>(IManager<T> manager)
        where T : Shipment
    {
        return manager.GetAll().Sum(s => s.CalculateShippingFee());
    }

    public static decimal CalculateAverageFee<T>(IManager<T> manager)
        where T : Shipment
    {
        if (manager.Count() == 0)
            return 0m;

        return manager.GetAll().Average(s => s.CalculateShippingFee());
    }

    public static double CalculateDeliveryRate<T>(IManager<T> manager)
        where T : Shipment
    {
        int total = manager.Count();
        if (total == 0)
            return 0;

        int delivered = GetDeliveredShipments(manager).Count;
        return 100.0 * delivered / total;
    }

    public static List<T> GetMostExpensiveShipments<T>(IManager<T> manager)
        where T : Shipment
    {
        List<T> shipments = manager.GetAll();
        if (shipments.Count == 0)
            return shipments;

        decimal highestFee = shipments.Max(s => s.CalculateShippingFee());
        return shipments.Where(s => s.CalculateShippingFee() == highestFee).ToList();
    }

    public static void DisplayReport<T>(IManager<T> manager)
        where T : Shipment
    {
        int total = manager.Count();
        int delivered = GetDeliveredShipments(manager).Count;

        Console.WriteLine($"Toplam gönderi sayısı: {total}");
        Console.WriteLine($"Teslim edilen gönderi sayısı: {delivered}");
        Console.WriteLine($"Bekleyen gönderi sayısı: {total - delivered}");
        Console.WriteLine($"Toplam ağırlık: {CalculateTotalWeight(manager)} kg");
        Console.WriteLine($"Toplam hizmet bedeli: {CalculateTotalFee(manager):N2} TL");
        Console.WriteLine($"Ortalama gönderi ücreti: {CalculateAverageFee(manager):N2} TL");
        Console.WriteLine($"Teslimat oranı: %{CalculateDeliveryRate(manager):F2}");

        if (total == 0)
            return;

        Console.WriteLine("En yüksek ücretli gönderiler");
        foreach (T item in GetMostExpensiveShipments(manager))
        {
            Console.WriteLine($"Takip numarası: {item.TrackingNumber}");
            Console.WriteLine($"Alıcı adı: {item.ReceiverName}");
            Console.WriteLine($"Gönderi ücreti: {item.CalculateShippingFee():N2} TL");
        }
    }
}
