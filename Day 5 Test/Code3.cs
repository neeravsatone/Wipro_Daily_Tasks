using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTest
{
    internal class Code3
    {
        static string ReduceString(string str, int k)
        {
            if (k <= 1) return "";
            Stack<(char ch, int count)> stack = new Stack<(char, int)>();

            foreach (char c in str)
            {
                if (stack.Count > 0 && stack.Peek().ch == c)
                {
                    var top = stack.Pop();
                    top.count++;

                    if (top.count != k)
                        stack.Push(top);
                }
                else
                {
                    stack.Push((c, 1));
                }
            }

            StringBuilder result = new StringBuilder();

            foreach (var item in stack)
            {
                result.Insert(0, new string(item.ch, item.count));
            }

            return result.ToString();
        }

        static void Main()
        {
            Console.WriteLine("Enter value of K: ");
            int k = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the string: ");
            string str = Console.ReadLine();

            Console.WriteLine(ReduceString(str, k));
        }
    }
}
