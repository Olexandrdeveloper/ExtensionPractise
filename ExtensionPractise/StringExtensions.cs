using System;
using System.Collections.Generic;
using System.Text;

namespace ExtensionPractise
{
    internal static class StringExtensions
    {
        public static int CountVowels(this string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;
            int count = 0;
            foreach (char c in str.ToLower())
            {
                if ("aeiou".Contains(c)) count++;
            }
            return count;
        }

        public static int CountConsonants(this string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;
            int count = 0;
            foreach (char c in str.ToLower())
            {
                if (char.IsLetter(c) && !"aeiou".Contains(c)) count++;
            }
            return count;
        }

        public static int CountSentences(this string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;
            char[] sentenceEndings = { '.', '!', '?' };
            int count = 0;
            foreach (char c in str)
            {
                if (Array.Exists(sentenceEndings, e => e == c)) count++;
            }
            return count;
        }

        public static string Reverse(this string str)
        {
            if (string.IsNullOrEmpty(str)) return str;
            char[] charArray = str.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }
    }
}
