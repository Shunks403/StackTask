using System.Text;

namespace StackTask;

internal static class Task4
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Завдання 4: Реалізуйте чергу, використовуючи два стеки ===");

            MyQueue queue = new MyQueue();

            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 — push (додати елемент у чергу)");
                Console.WriteLine("2 — pop (вилучити елемент із початку)");
                Console.WriteLine("3 — peek (переглянути перший елемент)");
                Console.WriteLine("4 — empty (перевірити, чи порожня черга)");
                Console.WriteLine("0 — вихід у головне меню");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть число: ");
                        if (int.TryParse(Console.ReadLine(), out int x))
                        {
                            queue.Push(x);
                            Console.WriteLine($"Додано: {x}");
                        }
                        else
                            Console.WriteLine("Некоректне число!");
                        break;

                    case "2":
                        try
                        {
                            int popped = queue.Pop();
                            Console.WriteLine($"Видалено: {popped}");
                        }
                        catch
                        {
                            Console.WriteLine("Черга порожня!");
                        }
                        break;

                    case "3":
                        try
                        {
                            Console.WriteLine($"Перший елемент: {queue.Peek()}");
                        }
                        catch
                        {
                            Console.WriteLine("Черга порожня!");
                        }
                        break;

                    case "4":
                        Console.WriteLine(queue.Empty() ? "Черга порожня." : "Черга має елементи.");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }

   
    public class MyQueue
    {
        private Stack<int> inputStack;
        private Stack<int> outputStack;

        public MyQueue()
        {
            inputStack = new Stack<int>();
            outputStack = new Stack<int>();
        }

        public void Push(int x)
        {
            inputStack.Push(x);
        }

        public int Pop()
        {
            if (Empty())
                throw new InvalidOperationException("Черга порожня!");

            MoveInputToOutputIfNeeded();
            return outputStack.Pop();
        }

        public int Peek()
        {
            if (Empty())
                throw new InvalidOperationException("Черга порожня!");

            MoveInputToOutputIfNeeded();
            return outputStack.Peek();
        }

        public bool Empty()
        {
            return inputStack.Count == 0 && outputStack.Count == 0;
        }

        private void MoveInputToOutputIfNeeded()
        {
            if (outputStack.Count == 0)
            {
                while (inputStack.Count > 0)
                {
                    outputStack.Push(inputStack.Pop());
                }
            }
        }
    }