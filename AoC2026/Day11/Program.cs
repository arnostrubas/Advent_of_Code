
using System.Data;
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
                if (instruction.CanBeExecuted(result)) result = instruction.Calculate(result);
            }
            return result;
        }
        private static long CalculateValue(long value, Instruction instruction)
        {
            if (instruction.FunctionType == FunctionType.plus)
            {
                return -instruction.Calculate(-value);
            }
            else
            {
                return instruction.Calculate(value);
            }
        }
        private static bool CanBeAdded(long newValue, Instruction instruction)
        {
            return instruction.CanBeExecuted(newValue);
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
            using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "testInput.txt")))
            {
                using (var reader = new StreamReader(fileStream))
                {
                    try
                    {
                        var line = "";
                        while ((line = reader.ReadLine()) != null)
                        {
                            var equation = line.Split(" = ")[1];

                            var operation = equation.Split(" ");

                            long functionNum = operation[0] == "acc" ? long.Parse(operation[2]) : functionNum = long.Parse(operation[0]);
                            var functionType = operation[0] == "acc" ? FunctionType.plus : FunctionType.minus;

                            var predicateType = PredicateType.no;
                            long? predicateNum = null;

                            if (equation.Contains("if"))
                            {
                                var ifCondition = equation.Split(" if ")[1];
                                var condition = ifCondition.Split(" ");

                                predicateType = condition[1] == "<" ? PredicateType.lower : PredicateType.higher;
                                predicateNum = long.Parse(condition[2]);
                            }
                            instructionList.Add(new Instruction(functionNum, predicateNum, functionType, predicateType));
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
        private static Instruction CombineTwoNonPredicateInstructions(Instruction firstInstruction, Instruction secondInstruction)
        {
            switch (firstInstruction.FunctionType, secondInstruction.FunctionType)
            {
                case (FunctionType.plus, FunctionType.plus):
                    return new Instruction(firstInstruction.ExpressionNumber + secondInstruction.ExpressionNumber,
                        null, FunctionType.plus, PredicateType.no);

                case (FunctionType.minus, FunctionType.minus):
                    return new Instruction(secondInstruction.ExpressionNumber - firstInstruction.ExpressionNumber,
                        null, FunctionType.plus, PredicateType.no);

                case (FunctionType.plus, FunctionType.minus):
                    return new Instruction(secondInstruction.ExpressionNumber - firstInstruction.ExpressionNumber,
                        null, FunctionType.minus, PredicateType.no);

                case (FunctionType.minus, FunctionType.plus):
                    return new Instruction(secondInstruction.ExpressionNumber + firstInstruction.ExpressionNumber,
                        null, FunctionType.minus, PredicateType.no);
            }
            throw new NotImplementedException();
        }
        private static Instruction CombinePredicateAndNonPredicateInstructions(Instruction firstInstruction, Instruction secondInstruction)
        {
            var basicInstruction = CombineTwoNonPredicateInstructions(firstInstruction, secondInstruction);

            var predicateInstruction = firstInstruction.PredicateType == PredicateType.no ? secondInstruction : firstInstruction;
            var nonPredicateInstruction = firstInstruction.PredicateType == PredicateType.no ? firstInstruction : secondInstruction;

            basicInstruction.PredicateType = predicateInstruction.PredicateType;

            switch (nonPredicateInstruction.FunctionType)
            {
                case (FunctionType.plus):
                    basicInstruction.PredicateNumber -= nonPredicateInstruction.ExpressionNumber;
                    break;
                case (FunctionType.minus):
                    basicInstruction.PredicateNumber -= nonPredicateInstruction.ExpressionNumber;
                    basicInstruction.PredicateNumber *= -1;
                    if (predicateInstruction.PredicateType == PredicateType.higher) basicInstruction.PredicateType = PredicateType.lower;
                    else if (predicateInstruction.PredicateType == PredicateType.lower) basicInstruction.PredicateType = PredicateType.higher;
                    break;
            }
            return basicInstruction;
        }
        private static Instruction CombineTwoPredicateInstructions(Instruction firstInstruction, Instruction secondInstruction)
        {
            throw new NotImplementedException();
        }
        private static Instruction CombineInstructions(Instruction firstInstruction, Instruction secondInstruction)
        {
            switch (firstInstruction.PredicateType, secondInstruction.PredicateType)
            {
                case (PredicateType.no, PredicateType.no):
                    return CombineTwoNonPredicateInstructions(firstInstruction, secondInstruction);

                // I lose information about any split
                case (PredicateType.no, _):
                case (_, PredicateType.no):
                    return CombinePredicateAndNonPredicateInstructions(firstInstruction, secondInstruction);

                case (_, _):
                    return CombineTwoPredicateInstructions(firstInstruction, secondInstruction);
            }
        }
        private static List<Instruction> CombineInstructionList(List<Instruction> instructions)
        {
            var instructionsList = new List<Instruction>();
            for (int i = 0; i < instructions.Count - 1; i++)
            {
                if (instructions[i].PredicateType == PredicateType.no || instructions[i + 1].PredicateType == PredicateType.no)
                {
                    instructionsList.Add(CombineInstructions(instructions[i], instructions[i + 1]));
                }
            }
            return instructionsList;
        }
        
        public static void Main()
        {
            var input = parseFile();

            Console.WriteLine(PartOne(2026, input));

            var result = CombineInstructionList(input);
            Console.WriteLine();

            //var partTwo = PartTwoBruteForce(2026, input);

            //foreach (var value in partTwo.Order()) Console.Write(value + ", ");
            //Console.WriteLine();
            //Console.WriteLine(partTwo.Count);
        }
    }
}

