using System;

class Day6
{
    public static UInt128 Part_two(List<List<string>> input)
    {
        List<List<UInt128>> numbers = new List<List<UInt128>>();
        for (int i = 0; i < input.Count - 1; i++)
        {
            List<UInt128> line = new List<UInt128>();
            for (int j = 0; j < input[i].Count - 1; j++)
            {
                UInt128 num = UInt128.Parse(input[i][j]);
                if (input[i][j].Length == 1) num *= 1000;
                else if (input[i][j].Length == 2) num *= 100;
                else if (input[i][j].Length == 3) num *= 10;
                line.Add(num);
            }
            numbers.Add(line);
        }
        UInt128 result = 0;
        for (int i = 0; i < numbers[0].Count; i++)
        {
            Console.WriteLine(numbers[0][i]); 
            Console.WriteLine(numbers[1][i]);
            Console.WriteLine(numbers[2][i]);
            Console.WriteLine(numbers[3][i]);
            UInt128 first = numbers[0][i] / 1000 * 1000 + numbers[1][i] / 1000 * 100 + numbers[2][i] / 1000 * 10 + numbers[3][i] / 1000;
            UInt128 second = (((numbers[0][i] % 1000) / 100) * 1000 + ((numbers[1][i] % 1000) / 100) * 100 + ((numbers[2][i] % 1000) / 100) * 10 + ((numbers[3][i] % 1000) / 100));
            UInt128 third = numbers[0][i] % 100 / 10 * 1000 + numbers[1][i] % 100 / 10 * 100 + numbers[2][i]% 100 / 10 * 10+ numbers[3][i] % 100 / 10;
            UInt128 fourth = numbers[0][i] % 10 * 1000 + numbers[1][i] % 10 * 100 + numbers[2][i] % 10 * 10 + numbers[3][i] % 10;
            Console.WriteLine(first + " " + second + " " + third + " " + fourth);
            Console.WriteLine();
            if (input[4][i] == "+") result += first + second + third + fourth;
            else if (input[4][i] == "*")
            {
                if (first == 0) first = 1;
                if (second == 0) second = 1;
                if (third == 0) third = 1;
                if (fourth == 0) fourth = 1;
                result += first * second * third * fourth;
            }
        }
        return result;
    }
    public static UInt128 Part_one(List<List<string>> input)
    {
        UInt128 result = 0;
        for (int i = 0; i < input[0].Count; i++)
        {
            if (input[4][i] == "+") result += UInt128.Parse(input[0][i]) + UInt128.Parse(input[1][i]) + UInt128.Parse(input[2][i]) + UInt128.Parse(input[3][i]);
            else if (input[4][i] == "*") result += UInt128.Parse(input[0][i]) * UInt128.Parse(input[1][i]) * UInt128.Parse(input[2][i]) * UInt128.Parse(input[3][i]);
        }
        return result;
    }
    public static void Main()
    {
        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        // true for part two, false for part one
        bool part_two = true;
        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PART SELECT !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        string path = "C:\\Users\\arnos\\Documents\\Osobní\\Programování\\Advent of code 2025\\Day 6\\Day 6\\input.txt";
        List<List<string>> input = new List<List<string>>();
        UInt128 result = 0;

        using (var fileStream = File.OpenRead(path))
        {
            using (var reader = new StreamReader(fileStream))
            {
                string? line = "";
                while ((line = reader.ReadLine()) != null) 
                { 
                    List<string> array = line.Split(' ').ToList();
                    List<string> list = new List<string>();
                    for (int i = 0; i < array.Count; i++) 
                    { 
                        if (array[i] != "") list.Add(array[i]);
                    }
                    input.Add(list);
                }
            }
        }
        if (part_two) result = Part_two(input);
        else result = Part_one(input);
        Console.WriteLine(result);
    }
}