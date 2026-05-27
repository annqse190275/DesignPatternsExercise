namespace ObserverPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var tracker = BitcoinPriceTracker.Instance;

            var investor1 = new Investor("Alice");
            var investor2 = new Investor("Bob");

            Console.WriteLine("=== Đăng ký ===");
            tracker.Attach(investor1);
            tracker.Attach(investor2);

            Console.WriteLine("\n=== Cập nhật giá ===");
            tracker.SetPrice(50000);

            Console.WriteLine("\n=== Cập nhật giá lần 2 ===");
            tracker.SetPrice(51000);

            Console.WriteLine("\n=== Hủy đăng ký ===");
            tracker.Detach(investor1);

            Console.WriteLine("\n=== Cập nhật giá lần 3 ===");
            tracker.SetPrice(52000);
        }
    }
}
