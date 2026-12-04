using System.Text;

Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    int count = 0;
    foreach (var line in input)
    {
        var distinct = line.Distinct().ToArray();
        var hasWildcards = distinct.Contains('?');
        var trim = line.Trim('?');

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

        count += FindTemplate(trim);
    }

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {count}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllText("input.txt").ReplaceLineEndings("");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var distinct = input.Distinct().ToArray();
    var trim = input.Trim('?');
    int count = 0;

    //count = Search(trim, distinct); - takes too long

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: {count}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static int FindTemplate(string input)
{
    for (int length = 2; length <= input.Length; length++)
    {
        var match = true;
        var substring = input[..length];
        var substringIdx = 0;
        for (int inputIdx = 0; inputIdx < input.Length; inputIdx++)
        {
            if (input[inputIdx] != substring[substringIdx] && substring[substringIdx] != '?' && input[inputIdx] != '?')
            {
                match = false;
                break;
            }
            if (input[inputIdx] != substring[substringIdx] && substring[substringIdx] == '?')
            {
                var sb = new StringBuilder(substring);
                sb[substringIdx] = input[inputIdx];
                substring = sb.ToString();
            }
            substringIdx++;
            if (substringIdx >= substring.Length) substringIdx = 0;
        }
        if (match)
        {
            return length;
        }
    }
    throw new Exception("No match found");
}
