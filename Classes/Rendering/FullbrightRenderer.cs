using ConsoleMaze.Enums;
using ConsoleMaze.Constants;
using ConsoleMaze.Interfaces;

namespace ConsoleMaze.Classes.Rendering
{
    internal class FullbrightRenderer : IRenderer
    {
        private Point PlayerPoint { get; set; }

        public bool ShowPath { get; set; } = false;

        public void DrawPlayer(Maze maze)
        {
            SymbolType tileType = maze[PlayerPoint.Left, PlayerPoint.Top];
            Draw(tileType, PlayerPoint.Left, PlayerPoint.Top);

            PlayerPoint = maze.PlayerPoint;
            Draw(SymbolType.Player, PlayerPoint.Left, PlayerPoint.Top);

            Console.SetCursorPosition(0, 0);
        }

        public void DrawMaze(Maze maze)
        {
            Console.SetCursorPosition(0, 0);
            for (int top = 0; top < maze.Height; top++)
            {
                for (int left = 0; left < maze.Width; left++)
                {
                    SymbolType symbolType = maze[left, top];
                    Console.Write(GetChar(symbolType));
                }
                Console.WriteLine();
            }
        }
        private void Draw(SymbolType symbolType, int left, int top)
        {
            Console.SetCursorPosition(left, top);

            char symbol = GetChar(symbolType);
            Console.Write(symbol);
        }

        private char GetChar(SymbolType type) => type switch
        {
            SymbolType.Player => Symbols.Player,
            SymbolType.Empty => Symbols.Empty,
            SymbolType.Wall => Symbols.Wall,
            SymbolType.Start => Symbols.Start,
            SymbolType.End => Symbols.End,
            SymbolType.Path => ShowPath ? Symbols.Path : Symbols.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
}
