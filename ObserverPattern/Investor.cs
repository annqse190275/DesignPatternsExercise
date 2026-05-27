using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPattern
{
    public class Investor : IBitcoinPriceObserver
    {
        public string Name { get; set; }

        public Investor(string name) => Name = name;

        public void Update(decimal price) => Console.WriteLine($"Investor {Name} get {price} Bitcoin");
        
        
    }
}
