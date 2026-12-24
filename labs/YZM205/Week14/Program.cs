using Week14.Models;

namespace Week14
{
    public class Program
    {
        public static void Main(string[] args)
        {
            StandardShipment standard = new StandardShipment("Mehmet", "İstanbul", 10, 5);
            ExpressShipment express = new ExpressShipment("Ali", "Samsun", 5, 3);

            System.Console.WriteLine($"{standard.TrackingNumber} - {standard.CalculateShippingFee()} - {Shipment.ShipmentCount}");
            System.Console.WriteLine($"{express.TrackingNumber} - {express.CalculateShippingFee()} - {Shipment.ShipmentCount}");
        }
    }
}