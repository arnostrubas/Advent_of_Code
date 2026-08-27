using System;

class Day5
{
    public static List<(UInt128, UInt128)> PutRangesTogether(List<(UInt128, UInt128)> limits)
    {
        bool change = true;
        while (change)
        {
            change = false;
            List<(UInt128, UInt128)> newLimits = new List<(UInt128, UInt128)>();
            int limitsCount = limits.Count;
            for (int i = 0; i < limits.Count; i++)
            {
                (UInt128 lower, UInt128 upper) = limits[i];
                bool added = false;
                for (int j = 0; j < newLimits.Count; j++)
                {
                    (UInt128 l, UInt128 u) = newLimits[j];
                    if (lower >= l && upper <= u)
                    {
                        added = true;
                        break;
                    }
                    else if (lower <= l && upper >= u)
                    {
                        newLimits[j] = (lower, upper);
                        added = true;
                        break;
                    }
                    else if (lower >= l && lower <= u)
                    {
                        newLimits[j] = (l, upper);
                        added = true;
                        break;
                    }
                    else if (upper >= l && upper <= u)
                    {
                        newLimits[j] = (lower, u);
                        added = true;
                        break;
                    }
                    else if (upper + 1 == l) 
                    {
                        newLimits[j] = (lower, u);
                        added = true;
                        break;
                    }
                    else if (u + 1 == lower)
                    {
                        newLimits[j] = (l, upper);
                        added = true;
                        break;
                    }
                }
                if (!added) newLimits.Add((lower, upper));
            }
            if (limitsCount != newLimits.Count) change = true;
            limits = newLimits;
        }
        return limits;
    }

    public static UInt128 PartTwo(List<(UInt128, UInt128)> limits)
    {
        UInt128 totalFresh = 0;
        for (int i = 0; i < limits.Count; i++)
        {
            (UInt128 l, UInt128 u) = limits[i];
            totalFresh += u - l + 1;
        }
        return totalFresh;
    }

    public static void Main()
    {
        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        // true for part two, falso for part one
        bool part_two = true;
        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        string path = "C:\\Users\\arnos\\Documents\\Osobní\\Programování\\Advent of code 2025\\Day 5\\Day 5\\input.txt";
        UInt128 result = 0;
        List<(UInt128, UInt128)> limits = new List<(UInt128, UInt128)>();

        using (var fileStream = File.OpenRead(path))
        {
            using (var reader = new StreamReader(fileStream))
            {
                string? line = "";
                while ((line = reader.ReadLine()) != "")
                {
                    if (line == null) break;
                    string[] bounds = line.Split('-');
                    UInt128 lower = UInt128.Parse(bounds[0]);
                    UInt128 upper = UInt128.Parse(bounds[1]);
                    limits.Add((lower, upper));
                }

                limits = PutRangesTogether(limits);

                if (!part_two)
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        UInt128 num = UInt128.Parse(line);
                        for (int i = 0; i < limits.Count; i++)
                        {
                            (UInt128 lower, UInt128 upper) = limits[i];
                            if (num >= lower && num <= upper)
                            {
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.Write("ID ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write(num);
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.Write(" is fresh, it lays in range: \n");
                                Console.ResetColor();
                                Console.WriteLine("   " + lower + "-" + upper);
                                Console.WriteLine();
                                result++;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Final ranges (total = "+ limits.Count + "):");
                    result = PartTwo(limits);
                    limits.Sort((x, y) => - y.Item1.CompareTo(x.Item1));
                    for (int i = 0; i < limits.Count; i++) 
                    {
                        (UInt128 lower, UInt128 upper) = limits[i];
                        Console.WriteLine(lower + "-" + upper);
                    }
                }
            }
        }
        Console.WriteLine("--------------------------------");
        Console.WriteLine("    Result: " + result);
        Console.WriteLine("--------------------------------");
    }
}