using System.Linq;

class Day9
{
    public static HashSet<Tuple<int, int>> ParseInput()
    {
        HashSet<Tuple<int, int>> red = new HashSet<Tuple<int, int>>();
        string path = "..\\..\\..\\input.txt";
        using (var fileStream = File.OpenRead(path))
        {
            using (var reader = new StreamReader(fileStream))
            {
                string? line = "";
                while ((line = reader.ReadLine()) != null)
                {
                    string[] coordinates = line.Split(',');
                    int x = int.Parse(coordinates[0]);
                    int y = int.Parse(coordinates[1]);
                    red.Add(new Tuple<int, int>(x, y));
                }
            }
        }
        return red;
    }
    public static HashSet<Tuple<int, int>> GetBorders(HashSet<Tuple<int, int>> red)
    {
        HashSet<Tuple<int, int>> borders = new HashSet<Tuple<int, int>>();
        Tuple<int, int> last = red.Last();
        foreach (Tuple<int,int> curr in red)
        {
            bool same_on_X = curr.Item1 == last.Item1;
            int start_X = same_on_X ? curr.Item1 : Math.Min(curr.Item1, last.Item1);
            int end_X = same_on_X ? curr.Item1 : Math.Max(curr.Item1, last.Item1);

            int start_Y = !same_on_X ? curr.Item2 : Math.Min(curr.Item2, last.Item2);
            int end_Y = !same_on_X ? curr.Item2 : Math.Max(curr.Item2, last.Item2);
            for (int i = start_X; i <= end_X; i++)
            {
                for (int j = start_Y; j <= end_Y; j++) borders.Add(new Tuple<int, int>(i, j));
            }
        }
        return borders;
    }
    
    public static long part_two(HashSet<Tuple<int, int>> borders, HashSet<Tuple<int, int>> red)
    {
        long result = 0;
        int i = 0;
        foreach (Tuple<int, int> first in red)
        {
            int j = 0;
            foreach (Tuple<int, int> second in red)
            {
                bool valid = true;
                int low_X = first.Item1 < second.Item1 ? first.Item1 : second.Item1;
                int high_X = first.Item1 > second.Item1 ? first.Item1 : second.Item1;
                int low_Y = first.Item2 < second.Item2 ? first.Item2 : second.Item2;
                int high_Y = first.Item2 > second.Item2 ? first.Item2 : second.Item2;
                if (borders.Any(t => t.Item1 > low_X && t.Item1 < high_X
                        && t.Item2 > low_Y && t.Item2 < high_Y))
                {
                    valid = false;
                } 
                if (valid) result = Math.Max(result, Math.Abs(first.Item1 - second.Item1) * Math.Abs(first.Item2 - second.Item2)); 

                Console.WriteLine(i + " " + j + " " + result);
                j++;
            }
            i++;
        }
        
        return result;
    }
    public static void Main()
    {
        HashSet<Tuple<int, int>> red = ParseInput();
        HashSet<Tuple<int, int>> borders = GetBorders(red);
        Console.WriteLine(part_two(borders, red));
    }
}