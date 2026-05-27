using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPattern
{
    public class BitcoinPriceTracker
    {
        private List<IBitcoinPriceObserver> observers = new List<IBitcoinPriceObserver>();
        public decimal Price { get; set; }

        private static BitcoinPriceTracker _instance;

        private BitcoinPriceTracker() { }

        public static BitcoinPriceTracker Instance => _instance == null ? new BitcoinPriceTracker() : _instance;

        public void Attach(IBitcoinPriceObserver observer)
        {
            observers.Add(observer);
            Console.WriteLine("Observer attached.");
        }

        public void Detach(IBitcoinPriceObserver observer)
        {
            observers.Remove(observer);
            Console.WriteLine("Observer detached.");
        }

        public void SetPrice(Decimal newPrice)
        {
            Price = newPrice;
            Notify();
        }

        public void Notify()
        {
            foreach (var observer in observers)
            {
                observer.Update(Price);
            }
        }
    }
}
