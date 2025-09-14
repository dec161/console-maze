using ConsoleMaze.Enums;

namespace ConsoleMaze.Classes
{
    internal class Maze(SymbolType[,] tiles, Point start, Point end)
    {
        private Point playerPoint = start;

        public int Width => tiles.GetLength(0);
        public int Height => tiles.GetLength(1);

        public Point PlayerPoint => playerPoint;
        public bool PlayerReachedEnd => PlayerPoint == end;

        public bool MovePlayer(Direction direction)
        {
            Point nextPoint = PlayerPoint.Move(direction);

            if (nextPoint.Left < 0 || nextPoint.Left >= Width
                || nextPoint.Top < 0 || nextPoint.Top >= Height
                || this[nextPoint.Left, nextPoint.Top] == SymbolType.Wall)
            {
                return false;
            }

            SymbolType currentTile = this[playerPoint.Left, playerPoint.Top];
            if (currentTile == SymbolType.Path)
            {
                SymbolType nextTile = this[nextPoint.Left, nextPoint.Top];
                switch (nextTile)
                {
                    case SymbolType.Empty:
                        this[nextPoint.Left, nextPoint.Top] = SymbolType.Path;
                        break;

                    case SymbolType.End:
                    case SymbolType.Path:
                        this[playerPoint.Left, playerPoint.Top] = SymbolType.Empty;
                        break;
                }
            }

            playerPoint = nextPoint;
            return true;
        }

        public SymbolType this[int left, int top]
        {
            get => tiles[left, top];
            private set => tiles[left, top] = value;
        }
    }
}
