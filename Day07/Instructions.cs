using System.Drawing;

namespace Day07
{
    public abstract record Instruction(string Key);

    public record BetweenInstruction(string Key, string Side1, string Side2) : Instruction(Key);

    public record DistanceInstruction(string Key, Size Distance, string TargetKey) : Instruction(Key);

    public record CoordinateInstruction(string Key, Point Coordinate) : Instruction(Key);
}
