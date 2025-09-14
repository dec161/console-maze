using System.Collections.Frozen;
using ConsoleMaze.Enums;
using ConsoleMaze.Interfaces;

namespace ConsoleMaze.Classes.Rendering
{
    internal class RendererFactory(FrozenDictionary<SymbolType, FallbackDictionary> symbols)
    {
        public IRenderer Create(RendererType type) => type switch
        {
            RendererType.FogOfWar => new FogOfWarRenderer(symbols),
            RendererType.Fullbright => new FullbrightRenderer(),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
}
