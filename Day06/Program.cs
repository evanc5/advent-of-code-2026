using System.Drawing;
using Day06;

Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var lights = new Lights();

    foreach (var line in input)
    {
        var split = line.Split('-');
        var side1 = int.Parse(split[0]);
        var side2 = split[1].Split(',').Select(int.Parse);

        lights.AddLight(side1, side2);
    }

    var center = lights.FindCenter();

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {center}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var lights = new Lights();

    foreach (var line in input)
    {
        var split = line.Split('-');
        var side1 = int.Parse(split[0]);
        var side2 = split[1].Split(',').Select(int.Parse);

        lights.AddLight(side1, side2);
    }

    lights.BuildMap(new Point(47, 30), new Point(29, 59), new Point(56, 35));

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: ");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}
