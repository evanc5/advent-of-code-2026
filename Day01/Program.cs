Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var counts = new Dictionary<string, int>();
    foreach (var line in input)
    {
        if (counts.TryGetValue(line, out int value))
        {
            counts[line] = ++value;
        }
        else
        {
            counts[line] = 1;
        }
    }

    var result = counts.OrderByDescending(x => x.Value)
                       .Take(3)
                       .Select(i => int.Parse(i.Key))
                       .Aggregate((a, b) => a * b);

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {result}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var counts = new Dictionary<string, int>();
    foreach (var line in input)
    {
        if (counts.TryGetValue(line, out int value))
        {
            counts[line] = ++value;
        }
        else
        {
            counts[line] = 1;
        }
    }

    var result = counts.OrderBy(x => x.Value)
                       .Take(3)
                       .Select(i => int.Parse(i.Key))
                       .Aggregate((a, b) => a * b);

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: {result}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}
