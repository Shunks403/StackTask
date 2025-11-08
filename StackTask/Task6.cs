using System.Text;

namespace StackTask;

internal static class Task6
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Завдання 6: Обчислення зворотної польської нотації ===");
        Console.WriteLine("Введіть токени через пробіл (наприклад: 2 1 + 3 *):");

        string input = Console.ReadLine();
        string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int result = EvalRPN(tokens);
        Console.WriteLine($"Результат: {result}");
    }

    public static int EvalRPN(string[] tokens)
    {
        Stack<int> stack = new Stack<int>();

        foreach (string token in tokens)
        {
            if (IsOperator(token))
            {
                int b = stack.Pop(); 
                int a = stack.Pop(); 
                int res = ApplyOperator(a, b, token);
                stack.Push(res);
            }
            else
            {
                stack.Push(int.Parse(token));
            }
        }

        return stack.Pop();
    }

    private static bool IsOperator(string token)
    {
        return token == "+" || token == "-" || token == "*" || token == "/";
    }

    private static int ApplyOperator(int a, int b, string op)
    {
        return op switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => a / b, 
            _ => throw new InvalidOperationException($"Невідомий оператор: {op}")
        };
    }
}