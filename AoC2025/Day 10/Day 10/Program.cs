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
        public static int part_two(List<Machine> machines)
        {
            int moves_needed = 0;

            foreach (var machine in machines)
            {
                Console.WriteLine(moves_needed);
                int moves = 0;
                HashSet<List<int>> possibilities = new HashSet<List<int>>();
                possibilities.Add(machine.voltages);
                bool solved = false;
                while (!solved)
                {
                    moves++;
                    Console.WriteLine(moves);
                    HashSet<List<int>> new_poss = new HashSet<List<int>>();
                    foreach (List<int> poss in possibilities)
                    {
                        if (poss.Min() >= 0)
                        {
                            foreach (List<int> control in machine.int_controls)
                            {
                                List<int> combination = new List<int>(poss);
                                foreach (int position in control) combination[position]--;
                                if (combination.Max() == 0 && combination.Min() == 0)
                                {
                                    solved = true;
                                    break;
                                }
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
        public static void Main()
        {
            List<Machine> machines = ParseInput();
            Console.WriteLine(part_one(machines));
            Console.WriteLine(part_two(machines));
        }
    }
}
