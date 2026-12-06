using Day05;

Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllText("input.txt").Trim().Split(' ');
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var buttons = new List<Button>();
    foreach (var token in input)
    {
        buttons.Add(new Button(token));
    }

    var numbers = new HashSet<int>();
    var currentValue = 0;
    foreach (var button in buttons)
    {
        currentValue = 0;
        currentValue = button.Press(currentValue);
        numbers.Add(currentValue);
    }

    foreach (var button1 in buttons)
    {
        foreach (var button2 in buttons)
        {
            currentValue = 0;
            currentValue = button1.Press(currentValue);
            currentValue = button2.Press(currentValue);
            numbers.Add(currentValue);
        }
    }

    foreach (var button1 in buttons)
    {
        foreach (var button2 in buttons)
        {
            foreach (var button3 in buttons)
            {
                currentValue = 0;
                currentValue = button1.Press(currentValue);
                currentValue = button2.Press(currentValue);
                currentValue = button3.Press(currentValue);
                numbers.Add(currentValue);
            }
        }
    }

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {numbers.Sum()}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllText("input.txt").Trim().Split(' ');
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var buttons = new List<Button>();
    foreach (var token in input)
    {
        buttons.Add(new Button(token));
    }

    var processed = new HashSet<int>();
    var queue = new Queue<int>();
    queue.Enqueue(0);

    while (queue.Count > 0)
    {
        var nextItem = queue.Dequeue();
        foreach (var button in buttons)
        {
            var nextResult = button.Press(nextItem);
            if (processed.Add(nextResult)) queue.Enqueue(nextResult);
        }
    }

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: {processed.Sum()}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}
