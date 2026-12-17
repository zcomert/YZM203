namespace Week13;

public class Product
{
    private static int _productCount = 0;
    private static int _lastProductId;

    private static int _totalStockQuantity = 0;
    private static int _totalSaleQuantity = 0;
    private static decimal _totalSalesRevenue = 0;

    public int Id { get; }
    public string Name { get; }
    public static string StoreName { get; }
    public decimal Price { get; }
    public int StockQuantity { get; }
    public int SoldQuantity { get; }
    public int RemainingQuantity => StockQuantity - SoldQuantity;
    public decimal SalesRevenue
    {
        get
        {
            return SoldQuantity * Price;
        }
    }

    public static int ProductCount => _productCount;

    public Product(string name, decimal price, int stockQuantity, int soldQuantity)
    {
        if (name.Equals(null) || name == "")
            throw new Exception("Name area is required!");
        if (price < 0)
            throw new Exception("Price must be greater than 0!");
        if (stockQuantity < soldQuantity)
            throw new Exception("Stock not cover this sale!");

        this.Name = name;
        this.Price = price;
        this.SoldQuantity = soldQuantity;
        this.StockQuantity = stockQuantity;

        this.Id = _lastProductId++;
        _productCount++;

        _totalSaleQuantity += SoldQuantity;
        _totalSalesRevenue += SalesRevenue;
        _totalStockQuantity += StockQuantity;
    }

    static Product()
    {
        StoreName = "MediaMarkt";
        _lastProductId = 1000;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Product Id: {Id}\nProduct Name: {Name}\nStore Name: {StoreName}\nProduct Price: {Price}\n"
        + $"Stock: {StockQuantity}\nSold: {SoldQuantity}\nSales: {SalesRevenue}\n"
        + $"Remaining: {RemainingQuantity}");
    }

    public static int GetTotalStockQuantity() => _totalStockQuantity;
    public static int GetTotalSaleQuantity() => _totalSaleQuantity;
    public static decimal GetTotalSalesRevenue() => _totalSalesRevenue;

    public static double CalculateSaleRate() => (double)_totalSaleQuantity / _totalStockQuantity * 100.0;
    public static double CalculateRemainingStockRate() => (double)(_totalStockQuantity - _totalSaleQuantity) / 100.0;
}

