using System;

namespace WcfServiceLibrary
{
    public class Service : IService
    {
        public int Add(int a, int b)
        {
            Console.WriteLine($"Отримано запит на додавання: {a} + {b}");
            return a + b;
        }

        public UserProfile GetUserAccess(string username)
        {
            Console.WriteLine($"Отримано запит користувача: {username}");
            return new UserProfile
                {
                    Username = username,
                    AccessLevel = 1
                };
        }
    }
}
