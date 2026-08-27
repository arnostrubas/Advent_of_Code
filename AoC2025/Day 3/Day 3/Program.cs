using System;

class Day3
{
    public static (int, int) NextHighest(int indexOfPreviousDigit, int[] numbers, int leftDigits)
    {
        int digit = 0;
        int indexDigit = 0;
        for (int i = indexOfPreviousDigit + 1; i < numbers.Length - leftDigits; i++)
        {
            if (numbers[i] > digit)
            {
                digit = numbers[i];
                indexDigit = i;
            }
        }
        return (digit, indexDigit);
    }
    public static void Main()
    {

        // !!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!
        // true for part two, false for part one
        bool part_two = true;
        // !!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!

        int opening = 2;
        if (part_two) opening = 12;

        UInt128 result = 0;
        int lineNumber = 0;
        string path = "C:\\Users\\arnos\\Documents\\Osobní\\Programování\\Advent of code 2025\\Day 3\\Day 3\\input.txt";

        using (var fileStream = File.OpenRead(path))
        {
            using (var reader = new StreamReader(fileStream))
            {
                string? line = "";
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    Console.Write("Line " + lineNumber.ToString("D3") + ": ");
                    int[] numbers = new int[line.Length];
                    for (int i = line.Length - 1; i >= 0; i--) 
                    {
                        numbers[i] = (char)line[i] - '0';
                    }
                    int nextIndex = -1;
                    int lastIndex = -1;
                    UInt128 number = 0;
                    for (int i = 0; i < opening; i++)
                    {
                        int sup = 0;
                        (sup, nextIndex) = NextHighest(nextIndex, numbers, opening - i - 1);
                        number *= 10;
                        number += (UInt128)sup;

                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        for (int j = lastIndex + 1; j < nextIndex; j++) Console.Write(numbers[j]);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(sup);
                        Console.ResetColor();

                        lastIndex = nextIndex;
                    }
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    for (int i = lastIndex + 1; i < numbers.Length; i++) Console.Write(numbers[i]);
                    Console.ResetColor();
                    Console.WriteLine();
                    result += number;
                }
            }
        }
        Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
        Console.WriteLine("                                            Result: " +  result);
        Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
    }
}