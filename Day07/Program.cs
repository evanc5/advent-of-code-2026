using System.Drawing;
using Day07;

Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var map = new Dictionary<string, Point>();
    var allKeys = new HashSet<string>();
    var allInstructions = new List<Instruction>();
    var necessaryPath = new HashSet<string>() { "SHOVEL" };
    Instruction shovelInstruction;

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
            map.Add(currentKey, point);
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

        allKeys.Add(currentKey);
        if (currentInstruction != null)
        {
            allInstructions.Add(currentInstruction);
            if (currentKey == "SHOVEL")
            {
                shovelInstruction = currentInstruction;
            }
        }
    }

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
                if (instruction is BetweenInstruction betweenInstruction)
                {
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
                }
                else if (instruction is DistanceInstruction distanceInstruction)
                {
                    if (necessaryPath.Add(distanceInstruction.TargetKey))
                    {
                        nextChecks.Add(distanceInstruction.TargetKey);
                        uncertain = true;
                    }
                }
            }
        }
    }

    var necessaryInstructions = allInstructions.Where(i => necessaryPath.Contains(i.Key));

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: ");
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
