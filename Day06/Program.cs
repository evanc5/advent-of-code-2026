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

    //light 3 is +9, +5 from light 1 on the same square
    //light 2 is -18, +29 from light 1 3 layers deeper; -27, +24 from light 3 3 layers deeper
    lights[1].Coordinates = new Point(47, 30);
    lights[2].Coordinates = new Point(29, 59);
    lights[3].Coordinates = new Point(56, 35);
    var corners1 = lights.FindCorners(lights[1].Layer);
    var corners2 = lights.FindCorners(lights[2].Layer);
    var corners3 = lights.FindCorners(lights[3].Layer);
    var line1 = lights.FindLine(lights[1]);
    var line2 = lights.FindLine(lights[2]);
    var line3 = lights.FindLine(lights[3]);
    var sharedCorner = lights.FindSharedCorner(lights[1], lights[3]);

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: ");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}
