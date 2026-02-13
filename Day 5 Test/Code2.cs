using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTest
{
    internal class Code2
    {
        static bool IsPalindromeSentence(string s)
        {
            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                while (left < right && !char.IsLetterOrDigit(s[left]))
                    left++;

                while (left < right && !char.IsLetterOrDigit(s[right]))
                    right--;

                if (char.ToLower(s[left]) != char.ToLower(s[right]))
                    return false;

                left++;
                right--;
            }
            return true;
        }
        static void Main()
        {
            Console.WriteLine("Enter the sentence: ");
            string s = Console.ReadLine();
            Console.WriteLine(IsPalindromeSentence(s));
        }
    }
}
