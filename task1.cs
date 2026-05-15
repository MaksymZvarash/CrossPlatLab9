using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть постфіксний вираз: ");
        string postfix = Console.ReadLine();

        string prefix = PostfixToPrefix(postfix);

        Console.WriteLine("\nПрефіксний вираз:");
        Console.WriteLine(prefix);
    }

    static bool IsOperator(char c)
    {
        return c == '+' ||
               c == '-' ||
               c == '*' ||
               c == '/' ||
               c == '^';
    }

    static string PostfixToPrefix(string postfix)
    {
        Stack<string> stack = new Stack<string>();

        foreach (char c in postfix)
        {
            // Пробіли пропускаються
            if (c == ' ')
                continue;

            if (!IsOperator(c))
            {
                stack.Push(c.ToString());
            }
            else
            {
                string op1 = stack.Pop();
                string op2 = stack.Pop();

                string expr = c + op2 + op1;

                stack.Push(expr);
            }
        }

        return stack.Pop();
    }
}