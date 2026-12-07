public class Day6
{
    public static int PartOne(Dictionary<int, HashSet<int>> dict)
    {
        var lastAdded = 0;
        var numbers = new HashSet<int>();
        foreach (var pair in dict) 
        { 
            if (pair.Value.Count <= 3)
            {
                numbers.Add(pair.Key);
            }
        }
        var change = false;
        var i = 0;
        do 
        { 
            change = false;
            var updatedNumbers = new HashSet<int>(numbers);
            foreach (var number in numbers)
            {
                foreach (var neighbour in dict[number])
                {
                    if (updatedNumbers.Add(neighbour))
                    {
                        if (neighbour == 2026) Console.WriteLine("2026:" + i);
                        if (neighbour == 1) Console.WriteLine("1:" + i);
                        if (neighbour == 2) Console.WriteLine("2:" + i);
                        if (neighbour == 3) Console.WriteLine("3:" + i);
                        change = true;
                        lastAdded = neighbour;
                    }
                }
            }
            numbers = updatedNumbers;
            i++;
        } while (change);
        return lastAdded;
    }
    private static List<Tuple<int, int>> CreateTuples(int x, int y, int i, int max)
    {
        return new List<Tuple<int, int>>()
            {
                new Tuple<int, int>(x + i, y + (max - i)),
                new Tuple<int, int>(x + i, y - (max - i)),
                new Tuple<int, int>(x - i, y + (max - i)),
                new Tuple<int, int>(x - i, y - (max - i)),
            };
    }
    private static Tuple<int, int> CalculateCoordinates(int[] distances)
    {
        var coordinates = new Tuple<int, int>[3] {
            new Tuple<int, int>(47, 30),
            new Tuple<int, int>(29, 59),
            new Tuple<int, int>(56, 35),
        };

        var possible = new HashSet<Tuple<int, int>>();
        for (int j = 0; j < 3; j++)
        {
            var newPossible = new HashSet<Tuple<int, int>>();
            for (int i = 0; i < distances[j]; i++)
            {
                foreach (var tuple in CreateTuples(coordinates[j].Item1, coordinates[j].Item2, i, distances[j]))
                { 
                    if (possible.Contains(tuple) || j == 0)
                    {
                        newPossible.Add(tuple);
                    }
                }
            }
            possible = newPossible;
        }

        foreach (var tuple in possible) Console.WriteLine($"{tuple.Item1},{tuple.Item2}");
        return new Tuple<int, int>(0, 0);
    }
    public static Tuple<int, int> PartTwo(Dictionary<int, HashSet<int>> dict)
    {
        var numbers = new HashSet<int>() { 2026 };
        var distances = new int[3];
        var change = false;
        var i = 1;
        do
        {
            change = false;
            var updatedNumbers = new HashSet<int>(numbers);
            foreach (var number in numbers)
            {
                foreach (var neighbour in dict[number])
                {
                    if (updatedNumbers.Add(neighbour))
                    {
                        change = true;
                        if (neighbour <= 3) distances[neighbour - 1] = i;
                    }
                }
            }
            numbers = updatedNumbers;
            i++;
        } while (change);

        return CalculateCoordinates(distances);
    }
    public static Dictionary<int, HashSet<int>> parseFile()
    {
        var dict = new Dictionary<int, HashSet<int>>();
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    var line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        var split = line.Split('-');

                        var left = int.Parse(split[0]);
                        var rightString = split[1].Split(',');

                        var right = new List<int>();
                        foreach (var item in rightString) right.Add(int.Parse(item));

                        foreach (var item in right)
                        {
                            if (dict.ContainsKey(left)) dict[left].Add(item);
                            else dict.Add(left, new HashSet<int>() { item });
                            if (dict.ContainsKey(item)) dict[item].Add(left);
                            else dict.Add(item, new HashSet<int>() { left });
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return dict;
    }
    public static void Main()
    {

        var dict = parseFile();

        Console.WriteLine(PartOne(dict));

        // TODO Part Two solution that gives the final answer, not just a possible options
        // Create the grid and position it
        var partTwo = PartTwo(dict);
    }
}

