using System.Collections.Frozen;
using ConsoleMaze.Enums;
using ConsoleMaze.Interfaces;

namespace ConsoleMaze.Classes.Rendering
{
    internal class RendererManager
    {
        private RenderUpdateManager RenderUpdateManager { get; }
        private FrozenDictionary<SymbolType, FallbackDictionary> Symbols { get; }
        private RendererType CurrentRendererType { get; set; }

        public RenderUpdateFlags RenderUpdateFlags
        {
            get => RenderUpdateManager.RenderUpdateFlags;
            set => RenderUpdateManager.RenderUpdateFlags = value;
        }

        public RendererManager(FrozenDictionary<SymbolType, FallbackDictionary> symbols, RendererType rendererType)
        {
            Symbols = symbols;
            CurrentRendererType = rendererType;
            RenderUpdateManager = new(CreateRenderer(CurrentRendererType));
        }

        public void Update(Maze maze) =>
            RenderUpdateManager.Update(maze);

        public void ShowPath() =>
            RenderUpdateManager.ShowPath = true;

        public void HidePath() =>
            RenderUpdateManager.ShowPath = false;

        public void SetRendererType(RendererType type)
        {
            if (CurrentRendererType != type)
            {
                CurrentRendererType = type;
                RenderUpdateManager.Renderer = CreateRenderer(CurrentRendererType);
            }
        }

        private IRenderer CreateRenderer(RendererType type) => type switch
        {
            RendererType.FogOfWar => new FogOfWarRenderer(Symbols),
            RendererType.Fullbright => new FullbrightRenderer(),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
}
