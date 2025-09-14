using ConsoleMaze.Enums;
using ConsoleMaze.Interfaces;

namespace ConsoleMaze.Classes.Rendering
{
    internal class RenderUpdateManager(IRenderer renderer)
    {
        private bool showPath = false;
        public RenderUpdateFlags RenderUpdateFlags { get; set; } = RenderUpdateFlags.All;

        public IRenderer Renderer
        {
            get => renderer;
            set
            {
                if (!renderer.Equals(value))
                {
                    renderer = value;
                    RenderUpdateFlags |= RenderUpdateFlags.UpdateMaze;
                }
            }
        }

        public bool ShowPath
        {
            get => showPath;
            set
            {
                if (showPath != value)
                {
                    showPath = value;
                    RenderUpdateFlags |= RenderUpdateFlags.UpdateMaze;
                }
            }
        }

        public void Update(Maze maze)
        {
            Renderer.ShowPath = ShowPath;

            int maxSingleFlagValue = 1 << Math.ILogB((int)RenderUpdateFlags.All);
            for (int flag = 1; flag <= maxSingleFlagValue; flag <<= 1)
            {
                switch (RenderUpdateFlags & (RenderUpdateFlags)flag)
                {
                    case RenderUpdateFlags.UpdateMaze:
                        Renderer.DrawMaze(maze);
                        RenderUpdateFlags |= RenderUpdateFlags.UpdatePlayer;
                        break;

                    case RenderUpdateFlags.UpdatePlayer:
                        Renderer.DrawPlayer(maze);
                        break;
                }
            }

            RenderUpdateFlags = RenderUpdateFlags.None;
        }
    }
}
