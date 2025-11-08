using System.Text;

namespace StackTask;

internal static class Task5
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Завдання 5: Декодувати рядок ===");
        Console.WriteLine("Введіть закодований рядок (наприклад: 3[a2[c]]):");
        string input = Console.ReadLine();

        string decoded = DecodeString(input);
        Console.WriteLine($"Декодований рядок: {decoded}");
    }

    public static string DecodeString(string s)
    {
        Stack<int> countStack = new Stack<int>();
        Stack<StringBuilder> stringStack = new Stack<StringBuilder>();
        StringBuilder currentString = new StringBuilder();
        int k = 0;

        foreach (char ch in s)
        {
            if (char.IsDigit(ch))
            {
                
                k = k * 10 + (ch - '0');
            }
            else if (ch == '[')
            {
                
                countStack.Push(k);
                stringStack.Push(currentString);
                currentString = new StringBuilder();
                k = 0;
            }
            else if (ch == ']')
            {
                
                StringBuilder decoded = currentString;
                currentString = stringStack.Pop();
                int repeatCount = countStack.Pop();

                for (int i = 0; i < repeatCount; i++)
                    currentString.Append(decoded);
            }
            else
            {
                
                currentString.Append(ch);
            }
        }

        return currentString.ToString();
    }
}