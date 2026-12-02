Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllText("input.txt").Trim();
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    Location currentLocation = Location.Red;
    Location nextLocation = Location.Red;
    var distance = 0;

    foreach (var instruction in input)
    {
        switch (instruction)
        {
            case 'r':
                nextLocation = Location.Red;
                break;
            case 'o':
                nextLocation = Location.Orange;
                break;
            case 'y':
                nextLocation = Location.Yellow;
                break;
            case 'g':
                nextLocation = Location.Green;
                break;
            case 'b':
                nextLocation = Location.Blue;
                break;
            case 'v':
                nextLocation = Location.Violet;
                break;
            default:
                continue;
        }

        var travelDistance = nextLocation - currentLocation;
        if (travelDistance < 1) travelDistance += 6;
        distance += travelDistance;
        currentLocation = nextLocation;
    }

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {distance}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllText("input.txt").Trim();
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var reds = input.Count(c => c == 'r');
    var oranges = input.Count(c => c == 'o');
    var yellows = input.Count(c => c == 'y');
    var greens = input.Count(c => c == 'g');
    var blues = input.Count(c => c == 'b');
    var violets = input.Count(c => c == 'v');

    var distance = 0;
    int currentLocation = (int)Location.Red;
    distance += reds * 6;
    distance += ProcessNextInstruction(violets, (int)Location.Violet, ref currentLocation);
    distance += ProcessNextInstruction(blues, (int)Location.Blue, ref currentLocation);
    distance += ProcessNextInstruction(greens, (int)Location.Green, ref currentLocation);
    distance += ProcessNextInstruction(yellows, (int)Location.Yellow, ref currentLocation);
    distance += ProcessNextInstruction(oranges, (int)Location.Orange, ref currentLocation);

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: {distance}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static int ProcessNextInstruction(int count, int nextLocation, ref int currentLocation)
{
    var distance = 0;
    var nextDistance = nextLocation - currentLocation;
    if (nextDistance < 1) nextDistance += 6;
    if (count > 1)
    {
        distance += nextDistance;
        count--;
        distance += count * 6;
        currentLocation = nextLocation;
    }
    else if (count == 1)
    {
        distance += nextDistance;
        currentLocation = nextLocation;
    }
    return distance;
}

enum Location
{
    Red = 0,
    Orange = 1,
    Yellow = 2,
    Green = 3,
    Blue = 4,
    Violet = 5
}
