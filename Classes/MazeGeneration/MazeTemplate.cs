using ConsoleMaze.Enums;

namespace ConsoleMaze.Classes.MazeGeneration
{
    internal class MazeTemplate
    {
        private MazeNode[,] Nodes { get; }

        public int Width => Nodes.GetLength(0);
        public int Height => Nodes.GetLength(1);

        public MazeTemplate(int width, int height)
        {
            Nodes = new MazeNode[width * 2 - 1, height * 2 - 1];

            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    this[i, j] = MazeNode.CreateUnvisited(SymbolType.Wall);
                }
            }
        }

        public MazeNode this[int i, int j]
        {
            get => Nodes[i, j];
            set => Nodes[i, j] = value;
        }

        public void Visit(Point point)
        {
            MazeNode node = this[point.Left, point.Top];

            node.IsVisited = true;
            if (node.SymbolType == SymbolType.Wall)
            {
                node.SymbolType = SymbolType.Empty;
            }
        }

        public Point Visit(Direction direction, Point point)
        {
            Point wallPoint = point.Move(direction);
            this[wallPoint.Left, wallPoint.Top].SymbolType = SymbolType.Empty;

            Point nextPoint = wallPoint.Move(direction);
            MazeNode node = this[nextPoint.Left, nextPoint.Top];

            node.IsVisited = true;
            if (node.SymbolType == SymbolType.Wall)
            {
                node.SymbolType = SymbolType.Empty;
            }

            return nextPoint;
        }

        public List<Direction> GetUnvisitedDirections(Point point)
        {
            List<Direction> result = [];

            foreach (Direction direction in Enum.GetValues(typeof(Direction)))
            {
                Point currentPoint = point.Move(direction).Move(direction);
                if (currentPoint.Left >= 0 && currentPoint.Left < Width
                    && currentPoint.Top >= 0 && currentPoint.Top < Height
                    && !this[currentPoint.Left, currentPoint.Top].IsVisited)
                {
                    result.Add(direction);
                }
            }

            return result;
        }

        public Maze ToMaze(Point start, Point end)
        {
            SymbolType[,] result = new SymbolType[Width + 2, Height + 2];
            for (int i = 0; i < result.GetLength(0); i++)
            {
                result[i, 0] = SymbolType.Wall;
                result[i, result.GetLength(1) - 1] = SymbolType.Wall;
            }

            for (int i = 1; i < result.GetLength(1) - 1; i++)
            {
                result[0, i] = SymbolType.Wall;
                result[result.GetLength(0) - 1, i] = SymbolType.Wall;
            }

            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    result[i + 1, j + 1] = this[i, j].SymbolType;
                }
            }

            result[start.Left + 1, start.Top + 1] = SymbolType.Start;
            result[end.Left + 1, end.Top + 1] = SymbolType.End;

            return new Maze(result, new Point(start.Left + 1, start.Top + 1), new Point(end.Left + 1, end.Top + 1));
        }
    }
}
