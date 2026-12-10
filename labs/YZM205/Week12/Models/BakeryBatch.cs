namespace Week12.Models;

public class BakeryBatch : IComparable<BakeryBatch>
{
    private int _sold;

    public int Id { get; }
    public required string ProductName { get; set; }
    public int Baked { get; set; }
    public int Sold
    {
        get { return _sold; }
        set
        {
            if (value < 0 || value > Baked)
                throw new Exception("Sold not be greater than Baked!");
            else
                _sold = value;
        }
    }
    public int Leftover => Baked - Sold;

    public int CompareTo(BakeryBatch? other)
        => Id.CompareTo(other.Id);

    public override string ToString()
    {
        return $"{Id} | {ProductName} | {Baked} | {Sold} | {Leftover}";
    }
}