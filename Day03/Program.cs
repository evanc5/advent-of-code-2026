Part1();
Part2();

static void Part1()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var rows = input.Length;
    var columns = input[0].Length;

    var trees = new HashSet<Point>();
    var count = 0;

    for (int x = 0; x < columns; x++)
    {
        for (int y = 0; y < rows; y++)
        {
            if (input[y][x] == '#')
            {
                trees.Add(new Point(x, y));
            }
        }
    }

    foreach (var tree in trees)
    {
        for (int i = 1; i < input.Length; i++)
        {
            var offsetX = tree.X + i;
            var offsetY = tree.Y + i;
            if (offsetX >= input.Length || offsetY >= input.Length) break;

            var topRight = new Point(tree.X + i, tree.Y);
            var bottomLeft = new Point(tree.X, tree.Y + i);
            var bottomRight = new Point(tree.X + i, tree.Y + i);

            if (trees.Contains(topRight) && trees.Contains(bottomLeft) && trees.Contains(bottomRight))
            {
                count++;
            }
        }
    }

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 1: {count}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

static void Part2()
{
    var input = File.ReadAllLines("input.txt");
    var startTime = System.Diagnostics.Stopwatch.GetTimestamp();

    var rows = input.Length;
    var columns = input[0].Length;

    var trees = new HashSet<Point>();
    var count = 0;

    for (int x = 0; x < columns; x++)
    {
        for (int y = 0; y < rows; y++)
        {
            if (input[y][x] == '#')
            {
                trees.Add(new Point(x, y));
            }
        }
    }

    foreach (var tree in trees)
    {
        for (int i = 1; i < input.Length; i++)
        {
            for (int j = 0; j < input.Length; j++)
            {
                var topRight = new Point(tree.X + i, tree.Y + j);
                var bottomLeft = new Point(tree.X - j, tree.Y + i);
                var bottomRight = new Point(tree.X + i - j, tree.Y + i + j);

                if (topRight.X >= input.Length || topRight.Y >= input.Length ||
                    bottomLeft.X < 0 || bottomRight.Y >= input.Length ||
                    bottomRight.X < 0 || bottomRight.X >= input.Length || bottomRight.Y >= input.Length) break;

                if (trees.Contains(topRight) && trees.Contains(bottomLeft) && trees.Contains(bottomRight))
                {
                    count++;
                }
            }
        }
    }

    var elapsedTime = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
    Console.WriteLine($"Part 2: {count}");
    System.Diagnostics.Debug.WriteLine($"Elapsed time: {elapsedTime}");
}

public struct Point
{
    public int X;
    public int Y;
    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}
