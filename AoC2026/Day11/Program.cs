
using System.Runtime.CompilerServices;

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
        private static long CalculateValue(long value, Instruction instruction)
        {
            if (instruction.FunctionType == FunctionType.plus)
            {
                return -instruction.Function(-value);
            }
            else
            {
                return instruction.Function(value);
            }
        }
        private static bool CanBeAdded(long newValue, Instruction instruction)
        {
            return instruction.Predicate(newValue);
        }
        private static HashSet<long> RevertInstruction(HashSet<long> values, Instruction instruction)
        {
            var result = new HashSet<long>();

            foreach (var value in values)
            {
                if (instruction.PredicateType == PredicateType.no)
                {
                    result.Add(CalculateValue(value, instruction));
                }
                else
                {
                    // the instruction cannot be completed on this value, so it just skipped it
                    if (!CanBeAdded(value, instruction)) result.Add(value);

                    // find previous value that would create the new one. Checks if it is possible
                    var previousValue = CalculateValue(value, instruction);
                    if (CanBeAdded(previousValue, instruction)) result.Add(previousValue);
                }
            }
            return result;
        }
        public static HashSet<long> PartTwoBruteForce(long initValue, List<Instruction> instructionList)
        {
            var values = new HashSet<long>();
            values.Add(initValue);

            instructionList.Reverse();

            int i = 0;
            foreach (var instruction in instructionList)
            {
                Console.WriteLine(i++ + ": " + values.Count());
                values = RevertInstruction(values, instruction);
            }

            return values;
        }
        public static List<Instruction> parseFile()
        {
            var instructionList = new List<Instruction>();
            using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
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
                            }
                            instructionList.Add(new Instruction(func, predicate, functionType, predicateType));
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
            var partTwo = PartTwoBruteForce(2026, input);

            //foreach (var value in partTwo.Order()) Console.Write(value + ", ");
            Console.WriteLine();
            Console.WriteLine(partTwo.Count);
        }
    }
}

