public class Day1
{
    public static int PartOne(string cycle, string input)
    {
        int numberOfSteps = 0;
        int currentPointId = 0;
        foreach (var nextPoint in input) 
        {
            do
            {
                currentPointId = (currentPointId + 1) % cycle.Length;
                numberOfSteps++;
            } while (nextPoint != cycle[currentPointId]) ;
        }
        return numberOfSteps;
    }
    public static int PartTwo(string input)
    {
        return input.Length * 6 - 5;
    }
    public static string? parseFile()
    {
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    string? line = reader.ReadLine();
                    return line;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return null;
    }
    public static void Main()
    {
        var cycle = "roygbv";
        var input = parseFile();

        if (input != null)
        {
            Console.WriteLine(PartOne(cycle, input));
            Console.WriteLine(PartTwo(input));
        }
    }
}

