using System;
using System.Data.Entity;
using System.Linq;

namespace Lab7ORM
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Лабораторная работа: Работа с БД через ORM ===");

            // Используем начальную инициализацию
            Database.SetInitializer(new DropCreateDatabaseAlways<ApplicationDbContext>());

            using (var db = new ApplicationDbContext())
            {
                // === 1. СОЗДАЕМ ДВУХ ПОЛЬЗОВАТЕЛЕЙ ===
                Console.WriteLine("\n1. Создаем двух пользователей:");

                var user1 = new Entities.User { Username = "user1" };
                var user2 = new Entities.User { Username = "user2" };

                db.Users.Add(user1);
                db.Users.Add(user2);
                db.SaveChanges();
                Console.WriteLine("   Созданы: user1 и user2");

                // === 2. ДОБАВЛЯЕМ ЗАКАЗ К ОДНОМУ ПОЛЬЗОВАТЕЛЮ ===
                Console.WriteLine("\n2. Добавляем заказ к user1:");

                var order = new Entities.Order
                {
                    ProductName = "Ноутбук",
                    ProductCount = 1,
                    UserId = user1.Id
                };

                db.Orders.Add(order);
                db.SaveChanges();
                Console.WriteLine("   Добавлен заказ: Ноутбук (1 шт)");

                // === 3. ПОЛУЧАЕМ ВСЕХ ПОЛЬЗОВАТЕЛЕЙ С ЗАКАЗАМИ (EAGER) ===
                Console.WriteLine("\n3. Получаем всех пользователей с заказами (EAGER загрузка):");

                var usersWithOrders = db.Users
                    .Include(u => u.Orders)  // EAGER загрузка - ВАЖНО!
                    .ToList();

                // === 4. ВЫВОДИМ В ТРЕБУЕМОМ ФОРМАТЕ ===
                Console.WriteLine("\n4. Результаты:");
                Console.WriteLine("================");

                foreach (var user in usersWithOrders)
                {
                    Console.WriteLine($"\nUser: {user.Username}");
                    Console.WriteLine("Orders:");

                    if (user.Orders != null && user.Orders.Any())
                    {
                        foreach (var userOrder in user.Orders)
                        {
                            Console.WriteLine($"- Product: {userOrder.ProductName}, Count: {userOrder.ProductCount}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("  No orders");
                    }
                }

                Console.WriteLine("\n================");
            }

            Console.WriteLine("\n✅ Лабораторная работа завершена!");
            Console.WriteLine("\nВсе SQL запросы выведены выше в консоль.");
            Console.ReadKey();
        }
    }
}