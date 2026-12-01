using Day_10;

namespace Day10
{
    public class Program
    {
        public static (ushort, ushort) parseLights(string input)
        {
            ushort result = 0b0;
            ushort length = 0b1;
            input = input[1..^1];

            for (int i = 0; i < input.Length; i++)
            {
                result <<= 1;
                length <<= 1;
                if (input[i] == '#') result ^= 0b1; 
            }
            length >>= 1;
            return (result, length);
        }
        public static ushort flipBites(ushort number)
        {
            ushort result = 0b0;

            while (number > 0)
            {
                ushort append = ((number & 0b1) == 0b1) ? (ushort)0b1 : (ushort)0b0;
                result ^= append;
                result <<= 1;
                number >>= 1;
            }
            return result;
        }
        public static ushort parseControl(string input, ushort length)
        {
            ushort result = 0b0;
            input = input[1..^1];
            string[] numbers = input.Split(',');
            foreach (string number in numbers) result ^= (ushort)(length >> (int.Parse(number)));
            return result;
        }
        public static List<int> parseControl(string input)
        {
            List<int> result = new List<int>();
            input = input[1..^1];
            string[] numbers = input.Split(',');
            foreach (string number in numbers) result.Add(int.Parse(number));
            return result;
        }
        public static (List<ushort>, List<List<int>>) parseControls(string[] input, ushort length)
        {
            List<ushort> ushort_result = [];
            List<List<int>> int_result = [];
            foreach (var part in input)
            {
                ushort_result.Add(parseControl(part, length));
                int_result.Add(parseControl(part));
            }
            return (ushort_result, int_result);
        }
        public static List<int> parseVoltages(string input)
        {
            List<int> result = new List<int>();
            input = input[1..^1];
            string[] numbers = input.Split(',');
            foreach (string number in numbers) result.Add(int.Parse(number));
            return result;
        }
        public static List<Machine> ParseInput()
        {
            List<Machine> machines = new List<Machine>();
            using (var fileStream = File.OpenRead("..\\..\\..\\input.txt"))
            {
                using (var reader = new StreamReader(fileStream))
                {
                    string? line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(' ');
                        (ushort lights, ushort length) = parseLights(parts[0]);
                        (List<ushort> ushort_controls, List<List<int>> int_controls) = parseControls(parts[1..^1], length);
                        List<int> voltages = parseVoltages(parts[^1]);
                        machines.Add(new Machine(lights, ushort_controls, int_controls, voltages));
                    }
                }
            }
            return machines;
        }
        public ushort applyControl(ushort lights, ushort control)
        {
            return (ushort)(lights ^ control);
        }
        public static int part_one(List<Machine> machines)
        {
            int moves_needed = 0;

            foreach (var machine in machines) 
            {
                int moves = 0;
                HashSet<ushort> possibilities = new HashSet<ushort>();
                possibilities.Add(machine.lights);
                bool solved = false;
                while (!solved)
                {
                    moves++;
                    HashSet<ushort> new_poss = new HashSet<ushort>();
                    foreach (ushort poss in possibilities)
                    {
                        for (int i = 0; i < machine.ushort_controls.Count; i++)
                        {
                            ushort combination = (ushort)(poss ^ machine.ushort_controls[i]);
                            if (combination == 0b0) 
                            { 
                                solved = true;
                                break;
                            }
                            else
                            {
                                new_poss.Add(combination);
                            }
                        }
                    }
                    possibilities = new_poss;
                }
                moves_needed += moves;
            }

            return moves_needed;
        }
        public static bool CanBeCompleted(Machine machine, List<int> clicks)
        {
            List<int> results = new List<int>(machine.voltages);
            for (int i = 0; i < machine.int_controls.Count; i++)
            {
                foreach (var control in machine.int_controls[i])
                {
                    results[control] -= clicks[control]; 
                }
            }
            return results.Max() == 0 && results.Min() == 0;
        }
        public static bool SolveEquation(List<int> equation, int result, AccumulatorClass acc, List<int> clicks, Machine machine)
        {
            if (result == 0) return true;
            if (result < 0) return false;
            int max = 0;
            int id = 0;
            for (int i = 0; i < equation.Count; i++)
            {
                if (equation[i] > max)
                {
                    max = equation[i];
                    id = i;
                } 
            }
            equation[id] = 0;
            for (int j = max; j > 0; j--)
            {
                int max_clicks = result / j;
                for (int i = max_clicks; i >= 0; i--)
                {
                    acc.Add(i);
                    clicks[id] = i;
                    result -= i * j;
                    if (SolveEquation(equation, result, acc, clicks, machine) && CanBeCompleted(machine,clicks)) return true;
                    result += i * j;
                    acc.Subtract(i);
                }
                equation[id]++;
            }
            return false;
        }
        public static List<int> CreateEquation(Machine machine)
        {
            List<int> equation = new List<int>();
            foreach (List<int> control in machine.int_controls) equation.Add(control.Count);
            return equation;
        }
        public static int part_two(List<Machine> machines)
        {
            int i = 1;
            AccumulatorClass acc = new AccumulatorClass();
            foreach (var machine in machines)
            {
                List<int> clicks = new List<int>();
                for (int j = 0; j < machine.int_controls.Count; j++) clicks.Add(0);
                if (!SolveEquation(CreateEquation(machine), machine.voltages.Sum(), acc, clicks, machine)) Console.WriteLine("F");
                Console.WriteLine(i + " " + acc.total);
                i++;
            }
            return acc.total;
        }
        public static void Main()
        {
            List<Machine> machines = ParseInput();
            Console.WriteLine(part_one(machines));
            Console.WriteLine(part_two(machines));
        }
    }
}
