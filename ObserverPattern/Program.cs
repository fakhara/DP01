internal class Program
{
    private static void Main(string[] args)
    {
        // Användning
        var stock = new Stock();
        var investor1 = new Investor("Alice");
        var investor2 = new Investor("Bob");

        stock.AddObserver(investor1);
        stock.AddObserver(investor2);

        stock.SetPrice(120);
        stock.SetPrice(95);
    }
    // Subject
    class Stock
    {
        private List<IStockObserver> observers = new();
        private int price;

        public void AddObserver(IStockObserver observer) => observers.Add(observer);
        public void SetPrice(int newPrice)
        {
            price = newPrice;
            foreach (var obs in observers) obs.Update(price);
        }
    }
    // Observer interface
    interface IStockObserver { void Update(int price); }

    // Concrete Observer
    class Investor : IStockObserver
    {
        private string name;
        public Investor(string name) => this.name = name;
        public void Update(int price) => Console.WriteLine($"{name} notified: Stock price is now {price}");
    }
}