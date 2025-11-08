using System.Text;

namespace StackTask;

 internal static class Task3
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Завдання 3: Мінімальний стек (MinStack) ===");

            MinStack minStack = new MinStack();

            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 — push (додати елемент)");
                Console.WriteLine("2 — pop (видалити верхівку)");
                Console.WriteLine("3 — top (переглянути верхівку)");
                Console.WriteLine("4 — getMin (отримати мінімум)");
                Console.WriteLine("0 — вихід у головне меню");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть число: ");
                        if (int.TryParse(Console.ReadLine(), out int val))
                        {
                            minStack.Push(val);
                            Console.WriteLine($"Додано: {val}");
                        }
                        else
                        {
                            Console.WriteLine("Некоректне число!");
                        }
                        break;

                    case "2":
                        try
                        {
                            minStack.Pop();
                            Console.WriteLine("Елемент видалено.");
                        }
                        catch
                        {
                            Console.WriteLine("Стек порожній!");
                        }
                        break;

                    case "3":
                        try
                        {
                            Console.WriteLine($"Верхівка стека: {minStack.Top()}");
                        }
                        catch
                        {
                            Console.WriteLine("Стек порожній!");
                        }
                        break;

                    case "4":
                        try
                        {
                            Console.WriteLine($"Мінімум у стеці: {minStack.GetMin()}");
                        }
                        catch
                        {
                            Console.WriteLine("Стек порожній!");
                        }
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

    
    public class MinStack
    {
        private Stack<int> stack;
        private Stack<int> minStack;

        public MinStack()
        {
            stack = new Stack<int>();
            minStack = new Stack<int>();
        }

        public void Push(int val)
        {
            stack.Push(val);
            if (minStack.Count == 0 || val <= minStack.Peek())
                minStack.Push(val);
        }

        public void Pop()
        {
            if (stack.Count == 0)
                throw new InvalidOperationException("Стек порожній!");

            int top = stack.Pop();
            if (top == minStack.Peek())
                minStack.Pop();
        }

        public int Top()
        {
            if (stack.Count == 0)
                throw new InvalidOperationException("Стек порожній!");

            return stack.Peek();
        }

        public int GetMin()
        {
            if (minStack.Count == 0)
                throw new InvalidOperationException("Стек порожній!");

            return minStack.Peek();
        }
    }