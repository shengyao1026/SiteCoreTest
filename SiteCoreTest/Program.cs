using System.Text.RegularExpressions;

namespace SiteCoreTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("start");
            bool test = PalindromDecode("a3b4$9(7a3@5c3@@");

            Console.WriteLine(test.ToString());
        }

        public static bool PalindromDecode(string input)
        {
            string target = DecodeInput(input);

            int firstIndex = 0;
            int lastIndex = target.Length - 1;

            while (firstIndex < lastIndex)
            {
                while (firstIndex < lastIndex && !IsLetter(target[firstIndex]))
                {
                    firstIndex++;
                }
                while (firstIndex > lastIndex && !IsLetter(target[lastIndex]))
                {
                    lastIndex--;
                }

                if (target[firstIndex] != target[lastIndex])
                {
                    return false;
                }
                firstIndex++;
                lastIndex--;
            }
            return true;
        }

        private static string DecodeInput(string input)
        {
            string target = "";

            for (int i = 0; i < input.Length; i++)
            {
                if (char.IsDigit(input[i]))
                {
                    for (int j = 0; j < int.Parse(input[i].ToString()) - 1; j++)
                    {
                        target += input[i - 1];
                    }
                }
                else
                {
                    target += input[i];
                }
            }
            return target;
        }

        //helper function
        private static bool IsLetter<T>(T value)
        {
            return Regex.IsMatch(value?.ToString() ?? "", @"^[a-zA-Z]+$");
        }
    }
}
