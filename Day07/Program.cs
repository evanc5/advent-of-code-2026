using System.Drawing;
using Day07;

Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var targetKey = "SHOVEL";

    var allInstructions = GatherInstructions(input);
    var necessaryPath = BuildNecessaryPath(targetKey, allInstructions);
    var necessaryInstructions = allInstructions.Where(i => necessaryPath.Contains(i.Key)).ToList();
    NavigateCriticalPath(necessaryInstructions);

    var result = ((CoordinateInstruction)necessaryInstructions.First(i => i.Key == targetKey)).Coordinate;

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {result.X},{result.Y}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var targetKey = "X";

    var allInstructions = GatherInstructions(input);
    var necessaryPath = BuildNecessaryPath(targetKey, allInstructions);
    var necessaryInstructions = allInstructions.Where(i => necessaryPath.Contains(i.Key)).ToList();

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: ");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static IEnumerable<Instruction> GatherInstructions(string[] input)
{
    var allInstructions = new List<Instruction>();
    foreach (var line in input)
    {
        var currentKey = line.Split(" is")[0];
        Instruction? currentInstruction = null;
        if (line.Contains("is at"))
        {
            var split = line.Split(" is at ");
            var coords = split[1].Split(',').Select(int.Parse).ToArray();
            var point = new Point(coords[0], coords[1]);
            allInstructions.Add(new CoordinateInstruction(currentKey, point));
        }
        else if (line.Contains("between"))
        {
            var split = line.Split(" is between ");
            var sides = split[1].Split(" and ");
            currentInstruction = new BetweenInstruction(currentKey, sides[0], sides[1]);
        }
        else if (line.Contains("from"))
        {
            var split = line.Split(" is ")[1].Split(" from ");
            var distance = split[0].Split(',').Select(int.Parse).ToArray();
            var target = split[1];
            currentInstruction = new DistanceInstruction(currentKey, new Size(distance[0], distance[1]), target);
        }

        if (currentInstruction != null)
        {
            allInstructions.Add(currentInstruction);
        }
    }
    return allInstructions;
}

static IEnumerable<string> BuildNecessaryPath(string targetKey, IEnumerable<Instruction> allInstructions)
{
    var necessaryPath = new HashSet<string>() { targetKey };
    bool uncertain = true;
    var nextChecks = necessaryPath.ToList();
    while (uncertain)
    {
        uncertain = false;
        var currentChecks = nextChecks.ToArray();
        nextChecks = [];
        for (int i = 0; i < currentChecks.Length; i++)
        {
            var relevantInstructions = allInstructions.Where(j => j.Key == currentChecks[i]);
            foreach (var instruction in relevantInstructions)
            {
                switch (instruction)
                {
                    case BetweenInstruction betweenInstruction:
                        if (necessaryPath.Add(betweenInstruction.Side1))
                        {
                            nextChecks.Add(betweenInstruction.Side1);
                            uncertain = true;
                        }
                        if (necessaryPath.Add(betweenInstruction.Side2))
                        {
                            nextChecks.Add(betweenInstruction.Side2);
                            uncertain = true;
                        }
                        break;
                    case DistanceInstruction distanceInstruction:
                        if (necessaryPath.Add(distanceInstruction.TargetKey))
                        {
                            nextChecks.Add(distanceInstruction.TargetKey);
                            uncertain = true;
                        }
                        break;
                }
            }
        }
    }

    return necessaryPath;
}

static void NavigateCriticalPath(List<Instruction> necessaryInstructions)
{
    while (necessaryInstructions.Any(i => i is not CoordinateInstruction))
    {
        var currentPass = necessaryInstructions.Where(i => i is not CoordinateInstruction).ToArray();
        foreach (var nextInstruction in currentPass)
        {
            switch (nextInstruction)
            {
                case BetweenInstruction betweenInstruction:
                    var side1 = necessaryInstructions.Where(i => i.Key == betweenInstruction.Side1);
                    var side2 = necessaryInstructions.Where(i => i.Key == betweenInstruction.Side2);
                    if (side1.Any(i => i is CoordinateInstruction) && side2.Any(i => i is CoordinateInstruction))
                    {
                        var instruction1 = (CoordinateInstruction)side1.First(i => i is CoordinateInstruction && i.Key == betweenInstruction.Side1);
                        var instruction2 = (CoordinateInstruction)side2.First(i => i is CoordinateInstruction && i.Key == betweenInstruction.Side2);
                        var coordinate1 = instruction1.Coordinate;
                        var coordinate2 = instruction2.Coordinate;

                        var x = (int)Math.Round((coordinate1.X + coordinate2.X) / 2.0);
                        var y = (int)Math.Round((coordinate1.Y + coordinate2.Y) / 2.0);
                        var newInstruction = new CoordinateInstruction(nextInstruction.Key, new Point(x, y));
                        necessaryInstructions.Remove(nextInstruction);
                        necessaryInstructions.Add(newInstruction);
                    }
                    break;
                case DistanceInstruction distanceInstruction:
                    var target = necessaryInstructions.Where(i => i.Key == distanceInstruction.TargetKey);
                    if (target.Any(i => i is CoordinateInstruction))
                    {
                        var targetInstruction = (CoordinateInstruction)target.First(i => i is CoordinateInstruction && i.Key == distanceInstruction.TargetKey);
                        var nextCoordinate = Point.Add(targetInstruction.Coordinate, distanceInstruction.Distance);
                        var newInstruction = new CoordinateInstruction(nextInstruction.Key, nextCoordinate);
                        necessaryInstructions.Remove(nextInstruction);
                        necessaryInstructions.Add(newInstruction);
                    }
                    break;
            }
        }
    }
}
