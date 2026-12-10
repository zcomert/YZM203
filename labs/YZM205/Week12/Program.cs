using Week12.Managers;
using Week12.Models;

namespace Week12
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BakeryManager manager = new BakeryManager();
            manager.Add(new BakeryBatch()
            {
                ProductName = "Simit",
                Baked = 15,
                Sold = 14
            });

            var result = manager.GetById(1);
            Console.WriteLine(result.ToString());
        }
    }
}