using System;

class Day2
{
    public static int NumberOfDigits(UInt128 number)
    {
        int number_of_digits = 0;
        while (number > 0)
        {
            number_of_digits++;
            number /= 10;
        }
        return number_of_digits;
    }

    public static UInt128 PartOne(UInt128 num)
    {
        UInt128 result = 0;
        int digits = NumberOfDigits(num);
        if (digits % 2 == 0)
        {
            UInt128 firstHalf = num / (UInt128)Math.Pow(10, (digits / 2));
            UInt128 secondHalf = num - firstHalf * (UInt128)Math.Pow(10, digits / 2);
            if (firstHalf == secondHalf) result = num;
        }
        if (result != 0)                                    // For fancy print
        {                                                   // For fancy print
            Console.Write("Invalid ID: ");                  // For fancy print
            Console.ForegroundColor = ConsoleColor.DarkRed; // For fancy print
            Console.Write(result);                          // For fancy print
            Console.WriteLine();                            // For fancy print
            Console.ResetColor();                           // For fancy print
        }                                                   // For fancy print
        return result;
    }
    public static UInt128 PartTwo(UInt128 num)
    {
        UInt128 result = 0;
        int digits = NumberOfDigits(num);
        for (int numOfParts = 2; numOfParts < digits + 1; numOfParts++)
        {
            if (digits % numOfParts == 0)
            {
                UInt128[] array = new UInt128[numOfParts];
                UInt128 sup = num;
                for (int j = 0; j < numOfParts; j++)
                {
                    UInt128 ten = 1;
                    for (int k = 0; k < digits / numOfParts; k++)
                    {
                        array[j] += ten * (sup % 10);
                        sup /= 10;
                        ten *= 10;
                    }
                }
                if (array.Distinct().Count() == 1)                  // For fancy print
                {                                                   // For fancy print
                    Console.Write("Invalid ID: ");                  // For fancy print
                    Console.ForegroundColor = ConsoleColor.DarkRed; // For fancy print
                    Console.Write(num);                             // For fancy print
                    Console.WriteLine();                            // For fancy print
                    Console.ResetColor();                           // For fancy print
                    result += num;
                    break;
                }
            }
        }
        return result;
    }

    public static void Main()
    {

        // !!!!!!!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!!!!!!
        // true for part two, false for part one
        bool part_two = true;
        // !!!!!!!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!!!!!!

        string path = "C:\\Users\\arnos\\Documents\\Osobní\\Programování\\Advent of code 2025\\Day 2\\Day2\\input.txt";
        UInt128 result = 0;

        using (var fileStream = File.OpenRead(path))
        {
            using (var reader = new StreamReader(fileStream))
            {
                string line = reader.ReadToEnd();
                string[] ranges = line.Split(',');
                for (int i = 0; i < ranges.Length; i++) {
                    string[] limits = ranges[i].Split('-');
                    UInt128 low = UInt128.Parse(limits[0]);
                    UInt128 up = UInt128.Parse(limits[1]);
                    Console.WriteLine("Investigating range: " + low + " - " + up);  // For fancy print
                    UInt128 temp = result;                                          // For fancy print
                    for (UInt128 j = low; j <= up; j++) {
                        if (part_two) result += PartTwo(j);
                        else result += PartOne(j);
                    }
                    if (temp == result)                                             // For fancy print
                    {                                                               // For fancy print
                        Console.ForegroundColor = ConsoleColor.Green;               // For fancy print
                        Console.WriteLine("No invalid IDs found!");                 // For fancy print
                        Console.ResetColor();                                       // For fancy print
                    }                                                               // For fancy print
                    Console.WriteLine();                                            // For fancy print
                }
            }
        }
        Console.WriteLine(result);
    }
}  