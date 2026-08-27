using System;
using System.Runtime.ExceptionServices;

class Day4
{
    public static bool Evaluate(List<List<bool>> rollMap, int k, int l)
    {
        if (k < 0 || k >= rollMap.Count) return false;
        if (l < 0 || l >= rollMap[k].Count) return false;
        return rollMap[k][l];
    }
    public static bool LessThanFourNeighbours(List<List<bool>> rollMap, int i, int j)
    {
        int numOfNeighbours = 0;
        for (int k = i - 1; k <= i + 1; k++) 
        {
            for (int l = j - 1; l <= j + 1; l++)
            {
                if (k == i && l == j) continue;
                if (Evaluate(rollMap, k, l)) numOfNeighbours++;
            }
        }
        return numOfNeighbours < 4;
    }

    public static int PartOne(List<List<bool>> rollMap)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        int result = 0;
        for (int i = 0; i < rollMap.Count; i++) 
        {
            for (int j = 0; j < rollMap[i].Count; j++) 
            {
                if (rollMap[i][j] && LessThanFourNeighbours(rollMap, i, j)) 
                { 
                    result++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("@ ");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }
                else if (rollMap[i][j]) Console.Write("@ ");
                else Console.Write(". ");
            }
            Console.WriteLine();
        }
        Console.ResetColor();
        return result;
    }

    public static int PartTwo(List<List<bool>> rollMap, bool print)
    {
        int result = 0;
        int temp = 0;
        int it = 0;
        do
        {
            it++;
            if (print) Thread.Sleep(500);
            if (print) Console.Clear();
            if (print) Console.WriteLine("-------------------------------------------------------------" + it + ". itteration-----------------------------------------------------------");
            temp = result;
            List<List<bool>> newRollMap = new List<List<bool>>();
            for (int i = 0; i < rollMap.Count; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                List<bool> row = new List<bool>();
                for (int j = 0; j < rollMap[i].Count; j++)
                {
                    if (rollMap[i][j] && LessThanFourNeighbours(rollMap, i, j))
                    {
                        result++;
                        row.Add(false);
                        if (print) Console.ForegroundColor = ConsoleColor.Red;
                        if (print) Console.Write("@ ");
                        if (print) Console.ForegroundColor = ConsoleColor.DarkGray;
                    }
                    else if (rollMap[i][j])
                    {
                        if (print) Console.Write("@ ");
                        row.Add(rollMap[i][j]);
                    }
                    else
                    {
                        if (print) Console.Write(". ");
                        row.Add(rollMap[i][j]);
                    }
                    
                }
                newRollMap.Add(row);
                if (print) Console.WriteLine();
            }
            if (print) Console.ResetColor();
            rollMap = newRollMap;
        } while (temp != result);
        return result;
    }

    public static void Main()
    {
        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        // true for part two, false for part one
        bool part_two = false;
        // if you use part two and this is true, you will be shown each itteration separetly
        bool show_itteration = true;
        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

        string path = "C:\\Users\\arnos\\Documents\\Osobní\\Programování\\Advent of code 2025\\Day 4\\Day 4\\input.txt";
        int result = 0;
        List<List<bool>> rollMap = new List<List<bool>>();

        using (var fileStream = File.OpenRead(path))
        {
            using (var reader = new StreamReader(fileStream)) 
            {
                string? line = null;
                while ((line = reader.ReadLine()) != null)
                {
                    List<bool> row = new List<bool>();
                    for (int i = 0; i < line.Length; i++) 
                    { 
                        if (line[i] == '@') row.Add(true);
                        else row.Add(false);
                    }
                    rollMap.Add(row);
                }
            }
        }
        if (part_two && show_itteration)
        {
            Console.WriteLine("Fullscreen console and scroll out so the next line is not on two lines. Then press enter");
            Console.WriteLine("888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888888");
            Console.ReadKey();
        } 
        if (part_two) result = PartTwo(rollMap, show_itteration);
        else result = PartOne(rollMap);
        Console.WriteLine("\n\n");
        Console.WriteLine("---------------------------------------------------------------------------------------------------------------------------------------");
        Console.WriteLine("                                  Total number of rolls that can be removed: " + result);
        Console.WriteLine("---------------------------------------------------------------------------------------------------------------------------------------");
    }
}