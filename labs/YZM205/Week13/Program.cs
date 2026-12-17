namespace Week13
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Product product1 = new Product("Macbook Pro", 150000, 20, 5);
            Product product2 = new Product("Mac Mini", 55000, 15, 2);

            product1.DisplayInfo();
            product2.DisplayInfo();

            Console.WriteLine();
            Console.WriteLine($"Count: {Product.ProductCount}");
            Console.WriteLine($"Total Sale: {Product.GetTotalSaleQuantity()}");
            Console.WriteLine($"Total Stock: {Product.GetTotalStockQuantity()}");
            Console.WriteLine($"Total Revenue: {Product.GetTotalSalesRevenue()}");
            Console.WriteLine($"Sale Rate: {Product.CalculateSaleRate()}");
            Console.WriteLine($"Stock Rate: {Product.CalculateRemainingStockRate()}");
        }
    }
}