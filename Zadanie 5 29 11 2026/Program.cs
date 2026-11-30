using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_5_29_11_2026
{
    public class Program
    {
        static void Main(string[] args)
        {

        }
    }
            public class PalindromeChecker
            {
            public bool IsPalindrome(string word)
            {
                if (string.IsNullOrEmpty(word))
                {
                    return false;
                }

                string cleaned = word.ToLower();
                string reversed = new string(cleaned.Reverse().ToArray());

                return cleaned == reversed;
            }
        }
    }