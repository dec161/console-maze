using ConsoleMaze.Classes.Rendering;
using ConsoleMaze.Classes.MazeGeneration;
using ConsoleMaze.Enums;

namespace ConsoleMaze.Classes
{
    internal class MazeGame(RendererManager rendererManager, MazeGenerator mazeGenerator)
    {
        private bool DoExit { get; set; } = false;

        public void Start(Random random)
        {
            Console.Write(
                "Управление:\n" +
                "Стрелки - передвижение\n" +
                "F/Shift + F - показать/убрать туман войны\n" +
                "G/Shift + G - убрать/показать решение\n" +
                "\n" +
                "Можно выйти в любое время, нажав Esc\n" +
                "\n" +
                "Нажмите любую клавишу, чтобы продолжить");
            Console.ReadKey(true);

            while (!DoExit)
            {
                Console.Clear();
                Console.WriteLine("Генерация лабиринта...");

                Maze maze = mazeGenerator.Generate(random);
                rendererManager.RenderUpdateFlags = RenderUpdateFlags.All;
                ShowMaze(maze);
            }

            Console.Clear();
        }

        private void ShowMaze(Maze maze)
        {
            Console.Clear();

            while (!DoExit && !maze.PlayerReachedEnd)
            {
                rendererManager.Update(maze);

                ConsoleKeyInfo input = Console.ReadKey(true);
                HandleMazeControl(maze, input);
            }

            if (maze.PlayerReachedEnd)
            {
                Console.Clear();
                Console.WriteLine("Вы прошли лабиринт!\nНачать заново? (y/[n])");
                ConsoleKeyInfo response = Console.ReadKey(true);
                if (response.Key != ConsoleKey.Y)
                {
                    DoExit = true;
                }
            }
        }

        private void HandleMazeControl(Maze maze, ConsoleKeyInfo input)
        {
            Point playerPoint = maze.PlayerPoint;

            switch (input.Key)
            {
                case ConsoleKey.UpArrow:
                    maze.MovePlayer(Direction.Up);
                    break;
                case ConsoleKey.DownArrow:
                    maze.MovePlayer(Direction.Down);
                    break;
                case ConsoleKey.LeftArrow:
                    maze.MovePlayer(Direction.Left);
                    break;
                case ConsoleKey.RightArrow:
                    maze.MovePlayer(Direction.Right);
                    break;
                case ConsoleKey.Escape:
                    DoExit = true;
                    return;
                case ConsoleKey.G:
                    if (input.Modifiers.HasFlag(ConsoleModifiers.Shift))
                    {
                        rendererManager.ShowPath();
                    }
                    else
                    {
                        rendererManager.HidePath();
                    }
                    break;
                case ConsoleKey.F:
                    if (input.Modifiers.HasFlag(ConsoleModifiers.Shift))
                    {
                        rendererManager.SetRendererType(RendererType.Fullbright);
                    }
                    else
                    {
                        rendererManager.SetRendererType(RendererType.FogOfWar);
                    }
                    break;
            }

            if (maze.PlayerPoint != playerPoint)
            {
                rendererManager.RenderUpdateFlags |= RenderUpdateFlags.UpdatePlayer;
            }
        }
    }
}
