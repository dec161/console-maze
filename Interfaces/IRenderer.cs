using ConsoleMaze.Classes;

namespace ConsoleMaze.Interfaces
{
    internal interface IRenderer
    {
        bool ShowPath { get; set; }
        void DrawPlayer(Maze maze);
        void DrawMaze(Maze maze);
    }
}
