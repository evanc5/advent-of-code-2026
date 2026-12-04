Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    int count = 0;
    int unprocessed = 0;
    foreach (var line in input)
    {
        var distinct = line.Distinct().ToArray();
        var hasWildcards = distinct.Contains('?');
        var wildcardCount = line.Count(c => c == '?');

        if (distinct.Length == 1 ||
            (distinct.Length == 2 && hasWildcards))
        {
            count++;
            continue;
        }

        if (distinct.Length == line.Length && !hasWildcards)
        {
            count += distinct.Length;
            continue;
        }

        var trim = line.Trim('?');
        if (!trim.Contains('?'))
        {
            count += Search(trim);
            continue;
        }

        unprocessed++;
    }

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {unprocessed}");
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

static string Printer(string sequence, int length)
{
    return string.Concat(Enumerable.Repeat(sequence, (length / sequence.Length) + 1))[..length];
}

static int Search(string input)
{
    for (int i = 2; i <= input.Length; i++)
    {
        var substring = input[..i];
        if (Printer(substring, input.Length) == input)
        {
            return i;
        }
    }
    throw new Exception("No match found");
}
