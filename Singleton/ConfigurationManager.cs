using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    public class ConfigurationManager
    {
        public string ConnectionString { get; set; } = "Server=localhost;Database=DB";

        private static ConfigurationManager _instance; 

        private ConfigurationManager()
        {
        }

        public static ConfigurationManager GetInstance()
        {
            if(_instance == null)
            {
                _instance = new ConfigurationManager();
            }
            return _instance;
        }

        public void ShowConfig()
        {
            if (ConnectionString != null)
            {
                Console.WriteLine($"Connection String: {ConnectionString}");
            }
            else
            {
                Console.WriteLine("No configuration found.");
            }
        }
    }
}
