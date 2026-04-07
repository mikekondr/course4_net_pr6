using System;
using System.ServiceModel;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            using (var host = new ServiceHost(typeof(WcfServiceLibrary.Service)))
            {
                host.Open();
                Console.WriteLine("Сервер WCF запущено. Натисніть будь-яку клвішу для зупинки сервера...");
                Console.ReadKey();
            }
        }
    }
}
