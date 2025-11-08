using System.Text;

namespace StackTask;

internal static class Task7
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Завдання 7: Найдовші дійсні дужки ===");
        Console.WriteLine("Введіть рядок із дужок (наприклад: )()()) ):");

        string s = Console.ReadLine();
        int result = LongestValidParentheses(s);

        Console.WriteLine($"Найдовші дійсні дужки мають довжину: {result}");
    }

    public static int LongestValidParentheses(string s)
    {
        Stack<int> stack = new Stack<int>();
        stack.Push(-1); 
        int maxLength = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
            {
                stack.Push(i);
            }
            else
            {
                stack.Pop();
                if (stack.Count == 0)
                {
                    stack.Push(i); 
                }
                else
                {
                    int length = i - stack.Peek();
                    maxLength = Math.Max(maxLength, length);
                }
            }
        }

        return maxLength;
    }
}