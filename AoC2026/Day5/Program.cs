public class Day5
{
    private static string PressButton(string numberString, string button)
    {
        int number = int.Parse(numberString);

        if (button.Length == 1)
        {
            return (number * 10 + int.Parse(button)).ToString();
        }
        else if (button[0] == '*')
        {
            return (number * int.Parse(button[1].ToString())).ToString();
        }
        else if (button[0] == '/')
        {
            return (number / int.Parse(button[1].ToString())).ToString();
        }
        else if (button == "bksp")
        {
            return (number / 10).ToString();
        }
        else if (button == "oct")
        {
            return Convert.ToString(number, 8);
        }
        else
        {
            return numberString.Replace(button[0], button[3]);
        }
    }
    public static int PartOne(List<string> input)
    {
        var uniqueNumbers = new HashSet<string>{ "0" };

        for (int i = 0; i < 3; i++)
        {
            var nextNumbers = new HashSet<string>(uniqueNumbers);
            foreach (var number in uniqueNumbers)
            {
                foreach (var button in input)
                {
                    nextNumbers.Add(PressButton(number, button));
                }
            }
            uniqueNumbers = nextNumbers;
        }

        var sum = 0;
        foreach (var number in uniqueNumbers)
        {
            sum += int.Parse(number);
        }
        return sum;
    }
    public static int PartTwo(List<string> input)
    {
        var uniqueNumbers = new HashSet<string> { "0" };
        var update = false;
        do
        {
            update = false;
            var nextNumbers = new HashSet<string>(uniqueNumbers);
            foreach (var number in uniqueNumbers)
            {
                foreach (var button in input)
                {
                    var newNumber = PressButton(number, button);
                    if (newNumber.Length < 5)
                    {
                        if (nextNumbers.Add(newNumber)) update = true;
                    }
                }
            }
            uniqueNumbers = nextNumbers;
        } while (update);

        var sum = 0;
        foreach (var number in uniqueNumbers)
        {
            sum += int.Parse(number);
        }
        return sum;
    }
    public static List<string> parseFile()
    {
        var buttons = new List<string>();
        using (var fileStream = File.OpenRead(Path.Combine("..", "..", "..", "input.txt")))
        {
            using (var reader = new StreamReader(fileStream))
            {
                try
                {
                    var line = reader.ReadLine();
                    if (line == null) throw new Exception("no input");
                    var buttonsBox = line.Split(' ');
                    foreach (var button in buttonsBox)
                    {
                        buttons.Add(button[1..^1]);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        return buttons;
    }
    public static void Main()
    {
        var input = parseFile();

        Console.WriteLine(PartOne(input));
        Console.WriteLine(PartTwo(input));
    }
}

