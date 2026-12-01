public class Day1
{
    public static int PartOne(Dictionary<int, int> Ids)
    {
        var sortedIds = Ids.OrderByDescending(x => x.Value).ToList();
        return sortedIds[0].Key * sortedIds[1].Key * sortedIds[2].Key;
    }
    public static int PartTwo(Dictionary<int, int> Ids)
    {
        var sortedIds = Ids.OrderBy(x => x.Value).ToList();
        foreach (var id in sortedIds) { Console.WriteLine(id); }
        return sortedIds[0].Key * sortedIds[1].Key * sortedIds[2].Key;
    }
    public static Dictionary<int, int> parseFile()
    {
        var Ids = new Dictionary<int, int>();
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    string? line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        int number = Convert.ToInt32(line);
                        Ids[number] = Ids.ContainsKey(number) ? Ids[number] + 1 : 0;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return Ids;
    }
    public static void Main()
    {
        var dictionary = parseFile();

        Console.WriteLine(PartOne(dictionary));
        Console.WriteLine(PartTwo(dictionary));
    }
}
    