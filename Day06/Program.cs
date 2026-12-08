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
    lights.FindCenter();

    //lights.BuildMap(new Point(47, 30), new Point(29, 59), new Point(56, 35));
    //light 3 is +9, +5 from light 1 on the same square
    //light 2 is -18, +29 from light 1 3 layers deeper; -27, +24 from light 3 3 layers deeper
    var corners1 = lights.FindCorners(lights.AllLights[1].Layer);
    var corners2 = lights.FindCorners(lights.AllLights[2].Layer);
    var corners3 = lights.FindCorners(lights.AllLights[3].Layer);
    var line1 = lights.FindLine(lights.AllLights[1]);
    var line2 = lights.FindLine(lights.AllLights[2]);
    var line3 = lights.FindLine(lights.AllLights[3]);

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: ");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}
