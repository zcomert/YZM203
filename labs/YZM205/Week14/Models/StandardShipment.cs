namespace Week14.Models;

public class StandardShipment : Shipment
{
    public int EstimatedDeliveryDays { get; }

    public StandardShipment(string receiverName, string address, decimal weight, int estimatedDeliveryDays)
    : base(receiverName, address, weight)
    {
        this.EstimatedDeliveryDays = estimatedDeliveryDays;
    }

    public override decimal CalculateShippingFee()
    {
        return 40 + Weight * 10;
    }

    public override string GetShipmentType()
    {
        return "Standard Shipment";
    }
}
