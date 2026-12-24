namespace Week14.Models;

public class ExpressShipment : Shipment
{
    public int EstimatedDeliveryHours { get; }

    public ExpressShipment(string receiverName, string address, decimal weight, int estimatedDeliveryHours) : base(receiverName, address, weight)
    {
        this.EstimatedDeliveryHours = estimatedDeliveryHours;
    }

    public override decimal CalculateShippingFee()
    {
        return 70 + Weight * 20;
    }

    public override string GetShipmentType()
    {
        return "Express Shipment";
    }
}
