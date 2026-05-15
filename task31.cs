using System;
using System.Collections;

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
        ArrayList stack = new ArrayList();

        foreach (char c in postfix)
        {
            if (c == ' ')
                continue;

            if (!IsOperator(c))
            {
                stack.Add(c.ToString());
            }
            else
            {
                string op1 = (string)stack[stack.Count - 1];
                stack.RemoveAt(stack.Count - 1);

                string op2 = (string)stack[stack.Count - 1];
                stack.RemoveAt(stack.Count - 1);

                string expr = c + op2 + op1;

                stack.Add(expr);
            }
        }

        return (string)stack[0];
    }
}