using System;

class Day6
{
    public static UInt128 Part_two(List<List<string>> input)
    {
        foreach (var lst in input) 
        { 
            foreach (var item in lst)
            { 
                Console.WriteLine(item); 
            } 
        }
        return 0;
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
        string path = "..\\..\\..\\input.txt";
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
        Console.ReadLine();
    }
}