public enum Direction
{
    up, down, left, right
}
public class Day9
{
    private static char GetPositionValue(List<List<char>> input, int i, int j)
    {
        if (i >= input.Count || i < 0) return '#';
        
        var row = input[i];

        if (j >= row.Count || j < 0) return '#';

        return row[j];
    }
    private static bool CanGoHere(Direction dir, char value)
    {
        var array = new List<char>();
        switch (dir)
        {
            case (Direction.up):
                array.AddRange('F', '|', '7', '.');
                break;
            case (Direction.down):
                array.AddRange('L', '|', 'J', '.');
                break;
            case (Direction.left):
                array.AddRange('L', '-', 'F', '.');
                break;
            case (Direction.right):
                array.AddRange('J', '-', '7', '.');
                break;
        }
        return array.Contains(value);
    }
    private static bool TrySolvePosition(List<List<char>> input, int i, int j)
    {
        var canGoUp = CanGoHere(Direction.up, GetPositionValue(input, i - 1, j));
        var canGoDown = CanGoHere(Direction.down, GetPositionValue(input, i + 1, j));
        var canGoRight = CanGoHere(Direction.right, GetPositionValue(input, i, j + 1));
        var canGoLeft = CanGoHere(Direction.left, GetPositionValue(input, i, j - 1));

        switch (canGoUp, canGoDown, canGoLeft, canGoRight) 
        {
            case (true, true, false, false):
                // up-down
                input[i][j] = '|';
                return true;
            case (true, false, true, false):
                // up-left
                input[i][j] = 'J';
                return true;
            case (true, false, false, true):
                // up-right
                input[i][j] = 'L';
                return true;
            case (false, true, true, false):
                // down-left
                input[i][j] = '7';
                return true;
            case (false, true, false, true):
                // down-right
                input[i][j] = 'F';
                return true;
            case (false, false, true, true):
                // left-right
                input[i][j] = '-';
                return true;
        }
        return false;
    }
    private static List<List<char>> FillGrid(List<List<char>> input)
    {
        var newGrid = new List<List<char>>(input);

        var change = false;
        do 
        { 
            change = false;
            for (int i = 0; i < newGrid.Count; i++)
            {
                for (int j = 0; j < newGrid[i].Count; j++)
                {
                    if (newGrid[i][j] == '.' && TrySolvePosition(input, i, j)) change = true;
                }
            }
        } while (change);
        return newGrid;
    }
    private static long TimeToPrint(List<List<char>> grid)
    {
        long result = 0;
        for (int i = 0; i < grid.Count(); i++)
        {
            for (int j = 0; j < grid[i].Count; j++)
            {

            }
        }
        return result;
    }
    private static void PrintGrid(List<List<char>> grid, string filePath = "output.txt")
    {
        IEnumerable<string> lines = grid.Select(row => new string(row.ToArray()));
        File.WriteAllLines(Path.Combine("..", "..", "..", filePath), lines);
    }
    public static long PartOne(List<List<char>> input)
    {
        var filledGrid = FillGrid(input);
        return TimeToPrint(filledGrid);
    }
    public static void PartTwo()
    {

    }
    public static List<List<char>> parseFile()
    {
        var input = new List<List<char>>();
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    var line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        var charLine = new List<char>();
                        foreach (var c in line) charLine.Add(c); 
                        input.Add(charLine);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return input;
    }
    public static void Main()
    {
        var input = parseFile();

        Console.WriteLine(PartOne(input));
        Console.WriteLine("PartTwo()");
    }
}


