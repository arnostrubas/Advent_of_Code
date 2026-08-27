using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;


class DayOne
{
    public static void Main()
    {
        //!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!
        // true for part two, false for part one
        const bool part_two = false;
        //!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!

        string path = "C:\\Users\\arnos\\Documents\\Osobní\\Programování\\Advent of code 2025\\Day 1\\Day1\\input.txt";
        int current = 50;
        int zeros = 0;

        using (var fileStream = File.OpenRead(path))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    string? line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        int move = 0;
                        int times = 1;
                        for (int i = line.Length - 1; i > 0; i--) { 
                            move += int.Parse(line[i].ToString()) * times;
                            times *= 10;
                        }
                        Console.Write(line + ": moving " + move + " times ");
                        if (line[0] == 'R')
                        {
                            int temp = zeros;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("right. \n");
                            Console.ResetColor();
                            Console.Write(current);
                            for (int i = 0; i < move; i++)
                            {
                                current += 1;
                                current %= 100;
                                if (part_two && current == 0) zeros++;
                            }
                            Console.Write(" ---> " + current + " (hit zero " + (zeros - temp) + " times)\n");
                        }
                        else if (line[0] == 'L') 
                        {
                            int temp = zeros;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("left. \n");
                            Console.ResetColor();
                            Console.Write(current);
                            for (int i = 0; i < move; i++)
                            {
                                current += 100 - 1;
                                current %= 100;
                                if (part_two && current == 0) zeros++;
                            }
                            Console.Write(" ---> " + current + " (hit zero " + (zeros - temp) + " times)\n");
                        } 
                        else throw new Exception("not starting with R or L");
                        Console.WriteLine();
                        if (!part_two && current == 0) zeros++;
                    }
                } 
                catch (Exception e){
                    Console.WriteLine(e.Message);
                }
            }
        }
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Total number of zeros: " + zeros);
        Console.WriteLine("--------------------------------");
    }
}


