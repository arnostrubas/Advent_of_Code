public class Day4
{
    public static bool SolveBarcode(List<char> barcode, int i)
    {
        var place = new char[i];
        for (int j = 0; j < place.Length; j++) place[j] = '?';
        for (int j = 0; j < barcode.Count; j++)
        {
            var c = barcode[j];
            if (c != '?')
            {
                var index = j % i;
                if (place[index] != '?' && place[index] != c) return false;
                place[index] = c;
            }
        }
        return true;
    }
    public static int PartOne(List<List<char>> input)
    {
        var instructions = 0;
        foreach (var barcode in input)
        {
            bool solved = false;
            for (int i = 1; i < barcode.Count; i++)
            {
                if (SolveBarcode(barcode, i))
                {
                    instructions += i;
                    solved = true;
                    break;
                }
            }
            if (!solved)
            { 
                instructions += barcode.Count;
            }
        }
        return instructions;
    }
    public static int PartTwo(List<char> input)
    {
        for (int i = 1; i < input.Count; i++)
        {
            if (SolveBarcode(input, i))
            {
                return i;
            }
        }
        return input.Count;
    }
    public static List<List<char>> parseFilePartOne()
    {
        var input = new List<List<char>>();
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    var line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        var barcode = new List<char>();
                        foreach (var item in line)
                        {
                            barcode.Add(item);
                        }
                        input.Add(barcode);
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return input;
    }
    public static List<char> parseFilePartTwo()
    {
        var input = new List<char>();
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    var line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        foreach (var item in line)
                        {
                            input.Add(item);
                        }
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return input;
    }
    public static void Main()
    {
        var inputOne = parseFilePartOne();
        Console.WriteLine(PartOne(inputOne));

        var inputTwo = parseFilePartTwo();
        Console.WriteLine(PartTwo(inputTwo));
    }
}
