using System.Data.Common;
using System.Runtime.InteropServices;
using ConsoleApp1.Entities;

namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        AppDbContext db = new AppDbContext();
        bool exit = false;

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("=== МЕНЮ ===");
            Console.WriteLine("1. Реєстрація користувача");
            Console.WriteLine("2. Перегляд наявних юзерів");
            Console.WriteLine("3. Вихід з застосунка");
            Console.Write("Выберите опцію (1-3): ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.WriteLine("Введіть імʼя: ");
                    string name = Console.ReadLine();

                    Console.WriteLine("Введіть логін: ");
                    string login = Console.ReadLine();

                    Console.WriteLine("Введіть пароль: ");
                    string password = Console.ReadLine();

                    User user = new User() { Name = name, Login = login, Password = password};
                    db.Users.Add(user);
                    db.SaveChanges();
                    break;
                case "2":
                    var users = db.Users.ToList();
                    foreach (var u in users)
                    {
                        Console.WriteLine($"Імʼя: {u.Name}. Логін: {u.Login}");
                    }
                    break;
                case "3":
                    Console.WriteLine("Вихід");
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Невірний вибір");
                    break;
            } 
             if (!exit)
            {
                Console.WriteLine("\nНатисніть будль яку кнопку");
                Console.ReadKey();
            }
        }
    }
}
