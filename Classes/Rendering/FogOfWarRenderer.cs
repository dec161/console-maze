using System.Collections.Frozen;
using ConsoleMaze.Constants;
using ConsoleMaze.Enums;
using ConsoleMaze.Interfaces;

namespace ConsoleMaze.Classes.Rendering
{
    internal class FogOfWarRenderer(IDictionary<SymbolType, FallbackDictionary> symbols) : IRenderer
    {
        private FrozenDictionary<SymbolType, FallbackDictionary> SymbolCollections { get; } = symbols.ToFrozenDictionary();
        private Point PlayerDrawnAt { get; set; }

        public bool ShowPath { get; set; } = false;

        public void DrawPlayer(Maze maze)
        {
            DrawVisibleArea(maze);

            SymbolType tileType = maze[PlayerDrawnAt.Left, PlayerDrawnAt.Top];
            Draw(maze, tileType, PlayerDrawnAt.Left, PlayerDrawnAt.Top);

            Draw(maze, SymbolType.Player, maze.PlayerPoint.Left, maze.PlayerPoint.Top);
            PlayerDrawnAt = maze.PlayerPoint;

            Console.SetCursorPosition(0, 0);
        }

        public void DrawMaze(Maze maze)
        {
            DrawMaze(maze, 0, 0, maze.Width, maze.Height);
        }

        private void DrawMaze(Maze maze, int left, int top, int width, int height)
        {
            int right = left + width;
            int bottom = top + height;

            for (int i = top; i < bottom; i++)
            {
                Console.SetCursorPosition(left, i);
                for (int j = left; j < right; j++)
                {
                    SymbolType symbolType = maze[j, i];
                    double distance = maze.PlayerPoint.Distance(j, i);
                    Console.Write(GetChar(symbolType, distance));
                }
            }
            Console.SetCursorPosition(0, 0);
        }

        private void DrawVisibleArea(Maze maze)
        {
            int maxShadeLevel = SymbolCollections.Values.Max(value => value.MaxKey);

            int left = Math.Max(maze.PlayerPoint.Left - maxShadeLevel, 0);
            int top = Math.Max(maze.PlayerPoint.Top - maxShadeLevel, 0);
            int width = Math.Min(2 * maxShadeLevel + 1, maze.Width - left);
            int height = Math.Min(2 * maxShadeLevel + 1, maze.Height - top);

            DrawMaze(maze, left, top, width, height);
        }

        private void Draw(Maze maze, SymbolType symbolType, int left, int top)
        {
            Console.SetCursorPosition(left, top);
            double distance = maze.PlayerPoint.Distance(left, top);
            Console.Write(GetChar(symbolType, distance));
        }

        private char GetChar(SymbolType type, double distance)
        {
            int distanceIndex = (int)Math.Round(distance);

            if (!ShowPath && type == SymbolType.Path)
            {
                type = SymbolType.Empty;
            }

            return SymbolCollections.TryGetValue(type, out FallbackDictionary? value)
                ? value[distanceIndex]
                : Symbols.Empty;
        }
    }
}
