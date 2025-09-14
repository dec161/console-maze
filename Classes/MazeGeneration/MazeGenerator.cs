using ConsoleMaze.Enums;

namespace ConsoleMaze.Classes.MazeGeneration
{
    internal class MazeGenerator
    {
        private int TemplateWidth { get; }
        private int TemplateHeight { get; }
        private int MinPathNodes { get; }
        private Point Start { get; set; }
        private Point End { get; set; }

        public MazeGenerator(int templateWidth, int templateHeight, int minPathNodes)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(templateWidth, 2);
            ArgumentOutOfRangeException.ThrowIfLessThan(templateHeight, 2);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(minPathNodes, templateWidth * templateHeight - 2);

            TemplateWidth = templateWidth;
            TemplateHeight = templateHeight;
            MinPathNodes = minPathNodes;
        }

        public Maze Generate(Random random)
        {
            MazeTemplate template;
            int pathNodes;

            do
            {
                (template, pathNodes) = GenerateMaze(random);
            }
            while (pathNodes < MinPathNodes);

            return template.ToMaze(Start, End);
        }

        private void RandomizePoints(Random random)
        {
            Start = new(random.Next(TemplateWidth / 2) * 2, random.Next(TemplateHeight / 2) * 2);
            do
            {
                End = new(random.Next(TemplateWidth / 2) * 2, random.Next(TemplateHeight / 2) * 2);
            }
            while (Start == End);
        }

        private (MazeTemplate, int) GenerateMaze(Random random)
        {
            MazeTemplate template = new(TemplateWidth, TemplateHeight);
            RandomizePoints(random);

            int pathNodes = 0;
            Stack<Point> stack = new();

            stack.Push(Start);

            while (stack.Count > 0)
            {
                Point point = stack.Pop();

                if (point == End)
                {
                    pathNodes = stack.Count;
                    MarkPath(template, new Stack<Point>(stack));
                }

                template.Visit(point);

                List<Direction> directions = template.GetUnvisitedDirections(point);

                if (directions.Count > 0)
                {
                    stack.Push(point);

                    int index = random.Next(directions.Count);
                    Direction direction = directions[index];

                    Point nextPoint = template.Visit(direction, point);
                    stack.Push(nextPoint);
                }
            }

            return (template, pathNodes);
        }

        private void MarkPath(MazeTemplate template, Stack<Point> points)
        {
            if (points.Count == 0)
            {
                return;
            }

            Point lastPoint = points.Pop();
            while (points.Count > 0)
            {
                Point point = points.Pop();
                Point midpoint = lastPoint.Midpoint(point);

                template[point.Left, point.Top].SymbolType = SymbolType.Path;
                template[midpoint.Left, midpoint.Top].SymbolType = SymbolType.Path;

                lastPoint = point;
            }

            Point lastMidpoint = lastPoint.Midpoint(End);
            template[lastMidpoint.Left, lastMidpoint.Top].SymbolType = SymbolType.Path;
        }
    }
}
