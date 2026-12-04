using System.Text;

Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    int count = 0;
    var unprocessedLines = new List<string>();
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

        count += Search(trim, distinct);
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

static string Printer(string sequence, int length)
{
    return string.Concat(Enumerable.Repeat(sequence, (length / sequence.Length) + 1))[..length];
}

static int Search(string input, char[] candidates)
{
    candidates = [.. candidates.Where(c => c != '?')];
    for (int instructions = 2; instructions <= input.Length; instructions++)
    {
        var substring = input[..instructions];
        if (substring.Contains('?'))
        {
            var options = FillWildcards(substring, candidates);
            foreach (var option in options)
            {
                var print = Printer(option, input.Length);
                if (WildcardEquals(print, input))
                {
                    return instructions;
                }
            }
        }
        else
        {
            var print = Printer(substring, input.Length);
            if (WildcardEquals(print, input))
            {
                return instructions;
            }
        }
    }
    throw new Exception("No match found");
}

static string[] FillWildcards(string input, char[] candidates)
{
    var wildcardOptions = new HashSet<string> { input };
    candidates = [.. candidates.Where(c => c != '?')];

    while (wildcardOptions.Any(s => s.Contains('?')))
    {
        var temp = wildcardOptions.ToHashSet();
        foreach (var option in temp)
        {
            wildcardOptions.Remove(option);
            int wildcardIdx = option.IndexOf('?');
            foreach (var c in candidates)
            {
                StringBuilder sb = new(option);
                sb[wildcardIdx] = c;
                wildcardOptions.Add(sb.ToString());
            }
        }
    }

    wildcardOptions = [.. wildcardOptions.Where(s => s.Distinct().Count() == candidates.Length)];

    return [.. wildcardOptions];
}

static bool WildcardEquals(string a, string b)
{
    if (a.Length != b.Length) return false;
    for (int i = 0; i < a.Length; i++)
    {
        if (a[i] != b[i] && a[i] != '?' && b[i] != '?') return false;
    }
    return true;
}
