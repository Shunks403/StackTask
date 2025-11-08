using System.Text;
using StackTask;

internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== РОЗДІЛ: СТЕК (STACK) ===");
                Console.WriteLine("Оберіть завдання для запуску:");
                Console.WriteLine("1 — Валідні дужки");
                Console.WriteLine("2 — Обхід бінарного дерева (Inorder Traversal)");
                Console.WriteLine("3 — Мінімальний стек");
                Console.WriteLine("4 — Реалізуйте чергу через стеки");
                Console.WriteLine("5 — Декодувати рядок");
                Console.WriteLine("6 — Обчислити вираз у зворотній польській нотації (RPN)");
                Console.WriteLine("7 — Найдовші дійсні дужки");
                Console.WriteLine("0 — Вихід");
                Console.Write("\nВаш вибір: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Task1.Run();
                        break;
                    case "2":
                        Task2.Run();
                        break;
                    case "3":
                        Task3.Run();
                        break;
                    case "4":
                        Task4.Run();
                        break;
                    case "5":
                        Task5.Run();
                        break;
                    case "6":
                        Task6.Run();
                        break;
                    case "7":
                        Task7.Run();
                        break;
                    case "0":
                        Console.WriteLine("До побачення!");
                        return;
                    default:
                        Console.WriteLine("Невірний вибір! Натисніть будь-яку клавішу...");
                        break;
                }

                Console.WriteLine("\n\nНатисніть будь-яку клавішу для повернення до меню...");
                Console.ReadKey();
            }
        }
    }