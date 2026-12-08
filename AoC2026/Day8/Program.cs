namespace Day8
{
    public class Day8
    {
        public static string PartOne(string seed, int passwordStart, int passwordLength)
        {
            int i = 0;
            var generatedString = seed;
            while (generatedString.Length < passwordStart + passwordLength)
            {
                var substring = new string(generatedString.Substring(i, i + 1).Reverse().ToArray());
                generatedString += substring;
                i++;
            }

            return generatedString.Substring(passwordStart - 1, passwordLength);
        }
        private static char FindOrigin(string seed, long position)
        {
            if (position <= seed.Length) return seed[(int)position - 1];

            long length = seed.Length;
            int i = 1;
            while (length < position)
            {
                length += i++;
            }
            var segmentStart = length - i + 2;
            var difference = position - segmentStart;

            return FindOrigin(seed, 2 * i - 3 - difference);
        }
        public static string PartTwo(string seed, int passwordStart, int passwordLength)
        {
            int i = 0;
            long length = seed.Length;
            var result = "";

            for (int j = 0; j < passwordLength; j++)
            {
                var next = FindOrigin(seed, passwordStart + j + 100000000000000);
                result += next;
            }

            return result;
        }
        public static void Main()
        {
            // Taken from input
            var seed = Input.Seed;
            var passwordStart = Input.Start;
            var passwordLength = Input.Length;

            Console.WriteLine(PartOne(seed, passwordStart, passwordLength));
            Console.WriteLine(PartTwo(seed, passwordStart, passwordLength));
        }
    }

}


