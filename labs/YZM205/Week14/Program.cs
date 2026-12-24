using Week14.Controllers;
using Week14.Interfaces;
using Week14.Models;

namespace Week14
{
    public class Program
    {
        public static void Main(string[] args)
        {

            Console.WriteLine($"Şirket adı: {Shipment.CompanyName}");
            Console.WriteLine($"Toplam gönderi sayısı: {Shipment.ShipmentCount}");
            Console.WriteLine("Gönderi sistemi kullanıma hazır.");

            var first = new StandardShipment("Ahmet Yılmaz", "İstanbul", 5m, 3);
            var second = new ExpressShipment("Ayşe Demir", "Ankara", 3m, 12);
            var third = new StandardShipment("Mehmet Kaya", "İzmir", 10m, 4);
            var fourth = new ExpressShipment("Zeynep Aksoy", "Bursa", 2m, 8);

            var shipments = new List<Shipment> { first, second, third, fourth };

            Console.WriteLine("\nGÖNDERİ BİLGİLERİ");
            foreach (Shipment item in shipments)
            {
                Console.WriteLine($"\nTakip numarası: {item.TrackingNumber}");
                Console.WriteLine($"Alıcı adı: {item.ReceiverName}");
                Console.WriteLine($"Adres: {item.Address}");
                Console.WriteLine($"Ağırlık: {item.Weight} kg");
                Console.WriteLine($"Gönderi türü: {item.GetShipmentType()}");
                Console.WriteLine($"Gönderi ücreti: {item.CalculateShippingFee():N2} TL");
            }
            Console.WriteLine($"Toplam gönderi sayısı: {Shipment.ShipmentCount}");

            IManager<Shipment> shipmentManager = new ShipmentManager<Shipment>();
            IManager<StandardShipment> standardManager = new ShipmentManager<StandardShipment>();
            IManager<ExpressShipment> expressManager = new ShipmentManager<ExpressShipment>();

            Console.WriteLine("\nGENERIC GÖNDERİ YÖNETİMİ");
            foreach (Shipment item in shipments)
            {
                if (shipmentManager.Add(item))
                    Console.WriteLine($"{item.TrackingNumber} numaralı gönderi eklendi.");
            }

            // Aynı nesnelerin referanslarını türe özgü listelere ekliyoruz.
            standardManager.Add(first);
            standardManager.Add(third);
            expressManager.Add(second);
            expressManager.Add(fourth);

            Console.WriteLine($"Toplam gönderi sayısı: {shipmentManager.Count()}");
            Console.WriteLine($"Standart gönderi sayısı: {standardManager.Count()}");
            Console.WriteLine($"Ekspres gönderi sayısı: {expressManager.Count()}");

            Console.WriteLine("\nTEKRARLI KAYIT DENETİMİ");
            if (!shipmentManager.Add(first))
                Console.WriteLine($"{first.TrackingNumber} numaralı gönderi zaten kayıtlıdır.");

            Console.WriteLine("\nGÖNDERİ ARAMA");
            foreach (int number in new[] { 1003, 9999 })
            {
                Console.WriteLine($"Aranan takip numarası: {number}");
                Shipment? result = shipmentManager.GetById(number);
                if (result is null)
                {
                    Console.WriteLine("Gönderi bulunamadı.");
                    continue;
                }

                Console.WriteLine($"Alıcı adı: {result.ReceiverName}");
                Console.WriteLine($"Adres: {result.Address}");
                Console.WriteLine($"Ağırlık: {result.Weight} kg");
                Console.WriteLine($"Gönderi türü: {result.GetShipmentType()}");
                Console.WriteLine($"Gönderi ücreti: {result.CalculateShippingFee():N2} TL");
            }

            // 4. Adım. Teslimat ve filtreleme
            Console.WriteLine("\nTESLİMAT İŞLEMLERİ");
            foreach (int number in new[] { 1001, 1002, 1001 })
            {
                if (ShipmentReport.DeliverShipment(shipmentManager, number))
                    Console.WriteLine($"{number} numaralı gönderi teslim edildi.");
                else if (shipmentManager.GetById(number) is null)
                    Console.WriteLine($"{number} numaralı gönderi bulunamadı.");
                else
                    Console.WriteLine($"{number} numaralı gönderi daha önce teslim edilmiştir.");
            }

            Console.WriteLine("\nTESLİM EDİLEN GÖNDERİLER");
            var delivered = ShipmentReport.GetDeliveredShipments(shipmentManager);
            foreach (Shipment item in delivered)
                Console.WriteLine($"{item.TrackingNumber}    {item.ReceiverName,-18} {item.GetShipmentType()}");
            Console.WriteLine($"Toplam teslim edilen gönderi: {delivered.Count}");

            Console.WriteLine("\nTESLİMAT BEKLEYEN GÖNDERİLER");
            var pending = ShipmentReport.GetPendingShipments(shipmentManager);
            foreach (Shipment item in pending)
                Console.WriteLine($"{item.TrackingNumber}    {item.ReceiverName,-18} {item.GetShipmentType()}");
            Console.WriteLine($"Toplam bekleyen gönderi: {pending.Count}");

            Console.WriteLine("\nAĞIRLIĞI EN AZ 5 KG OLAN GÖNDERİLER");
            foreach (Shipment item in ShipmentReport.GetShipmentsByWeight(shipmentManager, 5m))
                Console.WriteLine($"{item.TrackingNumber}    {item.ReceiverName,-18} {item.Weight} kg");

            Console.WriteLine("\nBEKLEYEN EKSPRES GÖNDERİLER");
            foreach (ExpressShipment item in ShipmentReport.GetPendingShipments(expressManager))
                Console.WriteLine($"{item.TrackingNumber}    {item.ReceiverName,-18} {item.Weight} kg");

            // 5. Adım. T her çağrıda yönetici türünden çıkarılır.
            Console.WriteLine($"\n{Shipment.CompanyName.ToUpperInvariant()} GÖNDERİ RAPORU");
            Console.WriteLine("\nGENEL GÖNDERİ İSTATİSTİKLERİ");
            ShipmentReport.DisplayReport(shipmentManager);

            Console.WriteLine("\nSTANDART GÖNDERİ İSTATİSTİKLERİ");
            ShipmentReport.DisplayReport(standardManager);

            Console.WriteLine("\nEKSPRES GÖNDERİ İSTATİSTİKLERİ");
            ShipmentReport.DisplayReport(expressManager);
        }
    }
}
