using System.Text;

namespace StackTask;

internal static class Task1
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Завдання 1: Валідні дужки ===");
        Console.WriteLine("Введіть рядок, який містить лише (), {}, [] :");
            
        string s = Console.ReadLine();

        bool isValid = IsValid(s);
        Console.WriteLine($"Результат: {isValid}");
    }

    public static bool IsValid(string s)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char c in s)
        {
            if (c == '(' || c == '{' || c == '[')
            {
                stack.Push(c);
            }
            else
            {
                if (stack.Count == 0)
                    return false;

                char open = stack.Pop();

                if (!IsMatchingPair(open, c))
                    return false;
            }
        }

        return stack.Count == 0;
    }

    private static bool IsMatchingPair(char open, char close)
    {
        return (open == '(' && close == ')') ||
               (open == '{' && close == '}') ||
               (open == '[' && close == ']');
    }
}