using System;
using Client.ServiceReference;

namespace Client
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            using (ServiceClient client = new ServiceClient())
            {
                Console.WriteLine("Клієнт WCF підключено. Натисніть Ctrl+C для завершення...");

                UserProfile profile = client.GetUserAccess("USER");
                if (profile != null)
                    Console.WriteLine($"\nНадано доступ користувачу {profile.Username}, рівень доступу: {profile.AccessLevel}");

                while (true)
                {
                    Console.Write("\nВведіть перше число: ");
                    int.TryParse(Console.ReadLine(), out int a);

                    Console.Write("Введіть друге число: ");
                    int.TryParse(Console.ReadLine(), out int b);

                    Console.WriteLine($"Відповідь WCF: {client.Add(a, b)}");
                }
            }
        }
    }
}
