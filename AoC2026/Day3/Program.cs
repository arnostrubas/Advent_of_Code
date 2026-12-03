public class Day3
{
    private static int countSquaresPartOne(List<List<bool>> grid, int i, int j)
    {
        int count = 0;
        int movingI = i + 1;
        int movingJ = j + 1;
        while (movingI < grid.Count && movingJ < grid[i].Count())
        {
            if (grid[movingI][j] && grid[i][movingJ] && grid[movingI][movingJ]) count++;
            movingI++;
            movingJ++;
        }
        return count;
    }
    private static int countSquaresPartTwo(List<List<bool>> grid, int i, int j, int size)
    {
        int count = 0;
        int offset = 1;
        while (offset <= size)
        {
            if (grid[i + offset][j] && 
                grid[i][j + size - offset] && 
                grid[i + size - offset][j + size] && 
                grid[i + size][j + offset]) count++;
            offset++;
        }
        return count;
    }
    public static int PartOne(List<List<bool>> grid)
    {
        var numberOfSquares = 0;
        for (int i = 0; i < grid.Count(); i++) 
        {
            var row = grid[i];
            for (int j = 0; j < row.Count(); j++)
            { 
                if (row[j])
                {
                    numberOfSquares += countSquaresPartOne(grid, i, j);
                }
            }
        }
        return numberOfSquares;
    }
    public static int PartTwo(List<List<bool>> grid)
    {
        var numberOfSquares = 0;
        for (int i = 0; i < grid.Count(); i++)
        {
            var row = grid[i];
            for (int j = 0; j < row.Count(); j++)
            {
                int size = 1;
                while (i + size < grid.Count && j + size < grid[i + size].Count())
                {
                    numberOfSquares += countSquaresPartTwo(grid, i, j, size);
                    size++;
                }
            }
        }
        return numberOfSquares;
    }
    public static List<List<bool>> parseFile()
    {
        var grid = new List<List<bool>>();
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    var line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        var gridRow = new List<bool>();
                        foreach (var c in line) gridRow.Add(c == '.' ? false : true);
                        grid.Add(gridRow);
                    }
                    
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return grid;
    }
    public static void Main()
    {
        var grid = parseFile();

        Console.WriteLine(PartOne(grid));
        Console.WriteLine(PartTwo(grid));
    }
}

