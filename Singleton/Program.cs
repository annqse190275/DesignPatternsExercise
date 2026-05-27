namespace Singleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConfigurationManager config;
            Console.WriteLine("Attempting to create multiple instances of ConfigurationManager...");
            Console.WriteLine("-----------------------");

            config = ConfigurationManager.GetInstance();

            Console.WriteLine("Initial Configuration: ");
            config.ShowConfig();
            Console.WriteLine("-----------------------");

            config.ConnectionString = "Server=hostServer;Database=myDB;"; 
            Console.WriteLine("Updated Configuration: ");
            config.ShowConfig(); 
            Console.WriteLine("-----------------------");

            ConfigurationManager AnotherConfig = ConfigurationManager.GetInstance();
            Console.WriteLine("Configuration from another reference: ");
            AnotherConfig.ShowConfig();
        }
    }
}
