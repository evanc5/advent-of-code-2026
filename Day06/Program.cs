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
    var candidateCoordinate1 = new Point(lights[1].Coordinates.X, lights[3].Coordinates.Y); //top left
    var candidateCoordinate2 = new Point(lights[3].Coordinates.X, lights[1].Coordinates.Y); //bottom right
    foreach (var l in line1) l.Coordinates = new Point(0, lights[1].Coordinates.Y);
    foreach (var l in line2) l.Coordinates = new Point(lights[3].Coordinates.X, 0);
    sharedCorner.Coordinates = candidateCoordinate2;
    lights.GatherCorners(sharedCorner);

    var targetLine = lights.FindLine(lights[2026]);
    //we know the only point with coordinates is the bottom right corner
    //suppose it is the bottom line and suppose the list is ordered right to left, X=knownCorner.X - targetline.indexof(2026), Y=knownCorner.Y
    //to be continued...

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: ");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}
