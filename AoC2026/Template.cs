public class DayX
{
    public static void PartOne()
    {

    }
    public static void PartTwo()
    {

    }
    public static void parseFile()
    {
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
    public static void Main()
    {
        parseFile();

        Console.WriteLine("PartOne()");
        Console.WriteLine("PartTwo()");
    }
}

