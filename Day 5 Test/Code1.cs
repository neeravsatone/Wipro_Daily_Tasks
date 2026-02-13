using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTest
{
    internal class Code1
    {
        static char FirstNonRepeating(string s)
        {
            int[] freq = new int[26];
            foreach (char c in s)
            {
                freq[c - 'a']++;
            }
            foreach (char c in s)
            {
                if (freq[c - 'a'] == 1)
                {
                    return c;
                }
            }
            return '$';
        }
        static void Main()
        {
            Console.WriteLine("Enter the string: ");
            string s = Console.ReadLine();
            Console.WriteLine(FirstNonRepeating(s));
        }
    }
}
