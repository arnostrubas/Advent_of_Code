using System.Collections.Generic;

class Day7
{
    public static int part_one(List<List<char>> input)
    {
        int result = 0;
        for (int i = 0; i < input.Count - 1; i++)
        {
            for (int j = 1; j < input[i].Count - 1; j++)
            {
                char c = input[i][j];
                if (c == '.') continue;
                else if (c == '|' && input[i + 1][j] == '.') input[i + 1][j] = '|';
                else if (c == '|' && input[i + 1][j] == '^')
                {
                    input[i + 1][j + 1] = '|';
                    input[i + 1][j - 1] = '|';
                    result++;
                }
                else if (c == 'S') input[i + 1][j] = '|';
            }
        }
        
        return result;
    }
    public static Int128 part_two(List<List<char>> input)
    {
        List<List<Int128>> number_input = new List<List<Int128>>();
        foreach (List<char> line in input)
        {
            List<Int128> number_line = new List<Int128>();
            number_line.Add(0);
            foreach (char c in line)
            {
                switch (c) 
                {
                    case '.': { number_line.Add(0); break; }
                    case '|': { number_line.Add(0); break; }
                    case '^': { number_line.Add(-2); break; }
                    case 'S': { number_line.Add(-3); break; }
                    default: { break; };
                }
            }
            number_line.Add(0);
            number_input.Add(number_line);
        }
        Int128 result = 0;
        for (int i = 0; i < number_input.Count - 1; i++)
        {
            for (int j = 0; j < number_input[i].Count; j++)
            {
                Int128 c = number_input[i][j];
                if (c > 0 && number_input[i + 1][j] >= 0) number_input[i + 1][j] += c;
                else if (c > 0 && number_input[i + 1][j] == -2)
                {
                    number_input[i + 1][j - 1] += c;
                    number_input[i + 1][j + 1] += c;
                }
                else if (c == -3) number_input[i + 1][j] = 1;
            }
        }
        foreach (Int128 c in number_input[number_input.Count - 1])
        {
            Console.Write(c + " ");
            if (c >= 0) result += c;
        }
        Console.WriteLine();
        return result;
    }
    public static void Main()
    {
        List<List<char>> input = new List<List<char>>();
        string path = "..\\..\\..\\input.txt";
        using (var fileStream = File.OpenRead(path))
        {
            using (var reader = new StreamReader(fileStream))
            {
                string? line = "";
                while ((line = reader.ReadLine()) != null)
                {
                    List<char> new_line = new List<char>();
                    foreach (char c in line)
                    {
                        new_line.Add(c);
                    }
                    input.Add(new_line);
                }
            }
        }
        Console.WriteLine(part_one(input));
        Console.WriteLine(part_two(input));
    }
}