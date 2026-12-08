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
        public static string PartTwo(string seed, int passwordStart, int passwordLength)
        {
            int i = 0;
            long length = seed.Length;

            while (length < 100000000000000 + passwordStart + passwordLength)
            {
                length += i++;
            }

            int n = i;
            var position = 100000000000000;

            while (position - n > passwordLength)
            {
                position -= n--;
            }
            var first = position;
            Console.WriteLine(n);

            n = i;
            position = 100000000000000 + passwordLength;

            while (position - n > passwordLength)
            {
                position -= n--;
            }
            var second = position;
            Console.WriteLine(n);

            return first + " " + second;
            return PartOne(seed, (int)first - 2, (int)(second - first));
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


