Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    long acc = 2026;
    foreach (var line in input)
    {
        var instruction = line[6..];
        if (instruction.Contains("if"))
        {
            var split = instruction.Split(" if acc ");
            instruction = split[0];
            var condition = split[1];
            var comparison = condition[0];
            var number = long.Parse(condition[2..]);
            if (comparison == '<' && acc >= number ||
                comparison == '>' && acc <= number)
            {
                continue;
            }
        }

        if (instruction.Contains("acc + "))
        {
            acc += long.Parse(instruction[6..]);
        }
        else if (instruction.Contains(" - acc"))
        {
            acc = long.Parse(instruction[..^6]) - acc;
        }
    }

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {acc}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: ");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}
