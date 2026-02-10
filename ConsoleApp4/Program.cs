using System.Text.RegularExpressions;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool test = PalindromDecode("a3b4$9(7a3@5");

            Console.WriteLine(test.ToString());
        }

        public static bool PalindromDecode(string input)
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


            int firstIndex = 0;
            int lastIndex = target.Length - 1;

            while (firstIndex < lastIndex)
            {
                while (!Regex.IsMatch(target[firstIndex].ToString(), @"^[a-zA-Z]+$"))
                {
                    firstIndex++;
                }
                while (!Regex.IsMatch(target[lastIndex].ToString(), @"^[a-zA-Z]+$"))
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
    }
}
