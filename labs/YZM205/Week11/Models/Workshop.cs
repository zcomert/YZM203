namespace Week11.Models;

public class Workshop : IComparable<Workshop>
{
    public string Code { get; set; }
    public string Title { get; set; }
    public int Capacity { get; set; }

    public int CompareTo(Workshop? other)
        => Code.CompareTo(other.Code);

    public override string ToString()
        => $"{Code} - {Title} - {Capacity}";
}