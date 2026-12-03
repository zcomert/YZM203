using Week10;

public class Program
{
    public static void Main()
    {
        SmartLight light = new SmartLight("Derslik Lambası");
        SmartFan fan = new SmartFan("Derslik Vantilatörü");

        light.SetLevel(80);
        fan.SetLevel(2);

        ISmartDevice[] devices = { light, fan };

        ClassroomController controller =
            new ClassroomController(devices);

        Console.WriteLine("AKILLI SINIF CİHAZ YÖNETİMİ");
        Console.WriteLine();

        Console.WriteLine("BAŞLANGIÇ DURUMLARI");
        Console.WriteLine();
        controller.DisplayStatuses();

        controller.TurnAllOn();

        Console.WriteLine();
        Console.WriteLine("BÜTÜN CİHAZLAR AÇILDI");
        Console.WriteLine();
        controller.DisplayStatuses();

        Console.WriteLine();
        Console.WriteLine("GEÇERSİZ SEVİYE DENEMELERİ");
        Console.WriteLine();

        bool lightUpdated = light.SetLevel(120);
        bool fanUpdated = fan.SetLevel(5);

        if (!lightUpdated)
        {
            Console.WriteLine(
                "Lamba için 120 değeri kabul edilmedi.");
        }

        if (!fanUpdated)
        {
            Console.WriteLine(
                "Vantilatör için 5 değeri kabul edilmedi.");
        }

        Console.WriteLine();
        controller.DisplayStatuses();

        controller.TurnAllOff();

        Console.WriteLine();
        Console.WriteLine("BÜTÜN CİHAZLAR KAPATILDI");
        Console.WriteLine();
        controller.DisplayStatuses();
    }
}