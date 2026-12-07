public class Day7
{
    private static Tuple<bool, Tuple<int, int>> ResolveAtInstruction(string instruction, int steps)
    {
        var split = instruction.Split("at ");
        var stringCoordinates = split[1].Split(',');
        return CreateReturnTuple(true, null, int.Parse(stringCoordinates[0]), int.Parse(stringCoordinates[1]));
    }
    private static Tuple<bool, Tuple<int, int>> ResolveFromInstruction(string instruction, Dictionary<string, List<string>> input, Dictionary<string, Tuple<int, int>> knownLocations, int steps)
    {
        var split = instruction.Split(" from ");
        var offset = split[0].Split(",");
        var coordinates = ResolveCoordinates(split[1], input, knownLocations, steps);
        
        return CreateReturnTuple(coordinates.Item1, null, coordinates.Item2.Item1 + int.Parse(offset[0]), coordinates.Item2.Item2 + int.Parse(offset[1]));
    }
    private static Tuple<bool, Tuple<int, int>> ResolveBetweenInstruction(string instruction, Dictionary<string, List<string>> input, Dictionary<string, Tuple<int, int>> knownLocations, int steps)
    {
        var instructions = instruction.Split(' ');
        var first = ResolveCoordinates(instructions[1], input, knownLocations, steps);
        var second = ResolveCoordinates(instructions[3], input, knownLocations, steps);

        var X = (first.Item2.Item1 + second.Item2.Item1) / 2;
        var Y = (first.Item2.Item2 + second.Item2.Item2) / 2;
        return CreateReturnTuple(first.Item1 && second.Item1, null, X, Y);
    }
    private static Tuple<bool, Tuple<int, int>> CreateReturnTuple(bool success, Tuple<int, int>? tuple = null, int X = 0, int Y = 0)
    {
        if (tuple != null) return new Tuple<bool, Tuple<int, int>>(success, tuple);
        return new Tuple<bool, Tuple<int, int>>(success, new Tuple<int, int>(X, Y));
    }
    private static Tuple<bool, Tuple<int, int>> ResolveCoordinates(string location, Dictionary<string, List<string>> input, Dictionary<string, Tuple<int,int>> knownLocations, int steps)
    {
        if (steps == 0) return CreateReturnTuple(false);
        steps--;
        if (knownLocations.ContainsKey(location))
        {
            return CreateReturnTuple(true, knownLocations[location]);
        }

        var instructions = input[location];

        foreach (var instruction in instructions)
        {
            if (instruction == null) throw new ArgumentNullException(nameof(instruction));

            if (instruction.Contains("at "))
            {
                var result = ResolveAtInstruction(instruction, steps);
                if (result.Item1) return CreateReturnTuple(true, result.Item2);
            }
            if (instruction.Contains("from "))
            {
                var result = ResolveFromInstruction(instruction, input, knownLocations, steps);
                if (result.Item1) return CreateReturnTuple(true, result.Item2);
            }
            if (instruction.Contains("between "))
            {
                var result = ResolveBetweenInstruction(instruction, input, knownLocations,steps);
                if (result.Item1) return CreateReturnTuple(true, result.Item2);
            }
        }
        return CreateReturnTuple(false);
    }
    public static Tuple<int,int> PartOne(Dictionary<string, List<string>> input)
    {
        return ResolveCoordinates("SHOVEL", input, new Dictionary<string, Tuple<int, int>>(), 1000).Item2;
    }
    public static Tuple<int, int> PartTwo(Dictionary<string, List<string>> input)
    {
        var knownLocations = new Dictionary<string, Tuple<int, int>>();
        var first = ResolveCoordinates("JQ", input, knownLocations, 1000).Item2;
        return first;
    }
    public static Dictionary<string, List<string>> parseFile()
    {
        var instructions = new Dictionary<string, List<string>>();
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    var line = " ";
                    while ((line = reader.ReadLine()) != null)
                    {
                        var parts = line.Split(" is ");
                        if (!instructions.ContainsKey(parts[0]))
                        {
                            instructions[parts[0]] = new List<string>();
                        }
                        instructions[parts[0]].Add(parts[1]);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return instructions;
    }
    public static void Main()
    {
        var input = parseFile();

        var partOneResult = PartOne(input);
        Console.WriteLine($"{partOneResult.Item1},{partOneResult.Item2}");

        var partTwoResult = PartTwo(input);
        Console.WriteLine($"{partTwoResult.Item1},{partTwoResult.Item2}");
    }
}

