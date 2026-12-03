using Week11.Managers;
using Week11.Models;

namespace Week11
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WorkshopManager manager = new WorkshopManager();
            manager.Add(new Workshop()
            {
                Code = "Yazilim Atolyesi",
                Title = "Bilgisayar Lab",
                Capacity = 125
            });
            manager.Add(new Workshop()
            {
                Code = "Z09",
                Title = "Bilgisayar Lab",
                Capacity = 45
            });
            manager.GetAll().ForEach(w => Console.WriteLine(w.ToString()));
            manager.Update("Z09", new Workshop() { Capacity = 55 });
            Console.WriteLine(manager.GetByCode("Z09").ToString());
        }
    }
}