using ConsoleMaze.Enums;

namespace ConsoleMaze.Classes
{
    internal readonly record struct Point(int Left, int Top)
    {
        public Point Move(Direction direction) => direction switch
        {
            Direction.Up => this with { Top = Top - 1 },
            Direction.Down => this with { Top = Top + 1 },
            Direction.Left => this with { Left = Left - 1 },
            Direction.Right => this with { Left = Left + 1 },
            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };

        public double Distance(int left, int top)
        {
            double distanceSquared = Math.Pow(left - Left, 2) + Math.Pow(top - Top, 2);
            return Math.Sqrt(distanceSquared);
        }

        public Point Midpoint(Point other) =>
            new((Left + other.Left) / 2, (Top + other.Top) / 2);
    }
}
