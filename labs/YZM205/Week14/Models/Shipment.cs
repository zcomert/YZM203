namespace Week14.Models;

public abstract class Shipment
{
    private static int _shipmentCount;
    private static int _lastTrackingNumber;

    private string _reciverName;
    private string _address;
    private decimal _weight;


    public string ReceiverName
    {
        get { return _reciverName; }
        set
        {
            if (value == null)
                throw new Exception("This info required!");
            _reciverName = value;
        }
    }

    public string Address
    {
        get { return _address; }
        set
        {
            if (value == null)
                throw new Exception("This info required!");
            _address = value;
        }
    }

    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value < 0)
                throw new Exception("Weight must be greater than 0!");
            _weight = value;
        }
    }

    public bool IsDelivered { get; private set; }
    public int TrackingNumber { get; }

    public static int ShipmentCount { get => _shipmentCount; }
    public static string CompanyName { get; }

    static Shipment()
    {
        Console.WriteLine("System started!");
        _shipmentCount = 0;
        _lastTrackingNumber = 1000;
        CompanyName = "XCompany";
    }

    protected Shipment(string receiverName, string address, decimal weight)
    {
        this.Weight = weight;
        this.ReceiverName = receiverName;
        this.Address = address;
        IsDelivered = false;
        TrackingNumber = _lastTrackingNumber++;
        _shipmentCount++;
    }


    public abstract decimal CalculateShippingFee();
    public abstract string GetShipmentType();

    public bool Deliver()
    {
        if (IsDelivered.Equals(true))
            throw new Exception("This cargo already delivered!");
        IsDelivered = true;
        return IsDelivered;
    }
}