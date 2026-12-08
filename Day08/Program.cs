using System.Text;

Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt").Select(s => s.Split(": ")[1]).ToArray();
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var seed = input[0];
    var start = int.Parse(input[1]);
    var length = int.Parse(input[2]);

    var sb = new StringBuilder(seed);
    var n = 1;
    while (sb.Length < start + length)
    {
        var startIdx = n - 1;
        var substring = sb.ToString().Substring(n - 1, n).Reverse();
        foreach (var c in substring)
        {
            sb.Append(c);
        }
        n++;
    }
    var result = sb.ToString().Substring(start - 1, length);

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {result}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllLines("input.txt").Select(s => s.Split(": ")[1]).ToArray();
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var seed = input[0];
    var start = int.Parse(input[1]) + 100000000000000;
    var length = int.Parse(input[2]);

    var sb = new StringBuilder(seed);
    var n = 1;
    while (sb.Length < start + length)
    {
        var startIdx = n - 1;
        var substring = sb.ToString().Substring(n - 1, n).Reverse();
        foreach (var c in substring)
        {
            sb.Append(c);
        }
        n++;
    }
    //var result = sb.ToString().Substring(start - 1, length);

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: ");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}
