namespace Day11
{
    public enum FunctionType
    {
        plus, minus
    }
    public enum PredicateType
    {
        higher, lower, no
    }
    public class Day11
    {
        public static long PartOne(int initValue, List<Instruction> instructionList)
        {
            long result = initValue;
            foreach (var instruction in instructionList)
            {
                if (instruction.Predicate(result)) result = instruction.Function(result);
            }
            return result;
        }
        public static Dictionary<long, List<Tuple<long, long>>> PartTwo(long initValue, List<Instruction> instructionList)
        {
            var values = new Dictionary<long, List<Tuple<long, long>>>();
            values.Add(initValue, new List<Tuple<long, long>>([new Tuple<long, long>(long.MinValue, long.MaxValue)]));
            instructionList.Reverse();
            foreach (var instruction in instructionList)
            {
                var newValues = new Dictionary<long, List<Tuple<long, long>>>();
                foreach (var combinations in values)
                {
                    foreach (var combination in combinations.Value)
                    {
                        if (combination.Item1 <= combination.Item2)
                        {
                            if (instruction.PredicateType == PredicateType.no)
                            {
                                if (instruction.FunctionType == FunctionType.plus)
                                {
                                    var key = -instruction.Function(-combinations.Key);
                                    if (!newValues.ContainsKey(key)) newValues[key] = new List<Tuple<long, long>>();
                                    newValues[key].Add(new Tuple<long, long>(combination.Item1, combination.Item2));
                                }
                                else
                                {
                                    var key = instruction.Function(combinations.Key);
                                    if (!newValues.ContainsKey(key)) newValues[key] = new List<Tuple<long, long>>();
                                    newValues[key].Add(new Tuple<long, long>(combination.Item1, combination.Item2));
                                }
                            }
                            else if (instruction.PredicateType == PredicateType.higher)
                            {
                                if (instruction.FunctionType == FunctionType.plus)
                                {
                                    var key = -instruction.Function(-combinations.Key);
                                    if (!newValues.ContainsKey(key)) newValues[key] = new List<Tuple<long, long>>();
                                    newValues[key].Add(new Tuple<long, long>(Math.Max(combination.Item1, instruction.Compare), combination.Item2));
                                }
                                else
                                {
                                    var key = instruction.Function(combinations.Key);
                                    if (!newValues.ContainsKey(key)) newValues[key] = new List<Tuple<long, long>>();
                                    newValues[key].Add(new Tuple<long, long>(Math.Max(combination.Item1, instruction.Compare), combination.Item2));
                                }

                                if (!newValues.ContainsKey(combinations.Key)) newValues[combinations.Key] = new List<Tuple<long, long>>();
                                newValues[combinations.Key].Add(new Tuple<long, long>(combination.Item1, Math.Min(combination.Item2, instruction.Compare)));
                            }
                            else
                            {
                                if (instruction.FunctionType == FunctionType.plus)
                                {
                                    var key = -instruction.Function(-combinations.Key);
                                    if (!newValues.ContainsKey(key)) newValues[key] = new List<Tuple<long, long>>();
                                    newValues[key].Add(new Tuple<long, long>(combination.Item1, Math.Min(combination.Item2, instruction.Compare)));
                                }
                                else
                                {
                                    var key = instruction.Function(combinations.Key);
                                    if (!newValues.ContainsKey(key)) newValues[key] = new List<Tuple<long, long>>();
                                    newValues[key].Add(new Tuple<long, long>(combination.Item1, Math.Min(combination.Item2, instruction.Compare)));
                                }

                                if (!newValues.ContainsKey(combinations.Key)) newValues[combinations.Key] = new List<Tuple<long, long>>();
                                newValues[combinations.Key].Add(new Tuple<long, long>(Math.Max(combination.Item1, instruction.Compare), combination.Item2));
                            }
                        }
                    }
                }
                values = newValues;
            }
            return values;
        }
        public static List<Instruction> parseFile()
        {
            var instructionList = new List<Instruction>();
            using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "testInput.txt")))
            {
                using (var reader = new StreamReader(fileStream))
                {
                    try
                    {
                        var line = "";
                        while ((line = reader.ReadLine()) != null)
                        {
                            var predicate = new Predicate<long>(_ => true);
                            var predicateType = PredicateType.no;
                            long compare = 0;
                            var func = new Func<long, long>(x => x);
                            var functionType = FunctionType.plus;

                            var equation = line.Split(" = ")[1];

                            var operation = equation.Split(" ");
                            if (operation[0] == "acc")
                            {
                                func = new Func<long, long>(x => x + long.Parse(operation[2]));
                                functionType = FunctionType.plus;
                            }
                            else
                            {
                                func = new Func<long, long>(x => long.Parse(operation[0]) - x);
                                functionType = FunctionType.minus;
                            }

                            if (equation.Contains("if"))
                            {
                                var ifCondition = equation.Split(" if ")[1];
                                var condition = ifCondition.Split(" ");
                                if (condition[1] == "<")
                                {
                                    predicate = new Predicate<long>(x => x < long.Parse(condition[2]));
                                    predicateType = PredicateType.lower;
                                }
                                if (condition[1] == ">")
                                {
                                    predicate = new Predicate<long>(x => x > long.Parse(condition[2]));
                                    predicateType = PredicateType.higher;
                                }
                                compare = long.Parse(condition[2]);
                            }
                            instructionList.Add(new Instruction(func, predicate, functionType, predicateType, compare));
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
            }
            return instructionList;
        }
        public static void Main()
        {
            var input = parseFile();

            Console.WriteLine(PartOne(2026, input));
            var partTwo = PartTwo(2026, input);

            var ids = new HashSet<long>();
            foreach (var combination in partTwo) 
            {
               ids.Add(combination.Key);
            }
            foreach (var id in ids.Order()) Console.Write(id + ", ");
            Console.WriteLine();
            Console.WriteLine(ids.Count);
        }
    }
}

