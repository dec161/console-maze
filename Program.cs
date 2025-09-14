using System.Collections.Frozen;
using ConsoleMaze.Classes;
using ConsoleMaze.Classes.MazeGeneration;
using ConsoleMaze.Classes.Rendering;
using ConsoleMaze.Constants;
using ConsoleMaze.Enums;

Dictionary<int, char> wallSymbols = new()
{
    [0] = Symbols.Wall,
    [2] = Symbols.WallLightShade,
    [3] = Symbols.WallMediumShade,
    [5] = Symbols.WallDarkShade,
    [6] = Symbols.Empty
};

Dictionary<int, char> pathSymbols = new()
{
    [0] = Symbols.Empty,
    [5] = Symbols.PathShine,
    [6] = Symbols.Path,
    [8] = Symbols.Empty
};

FrozenDictionary<SymbolType, FallbackDictionary> symbols = new Dictionary<SymbolType, FallbackDictionary>
{
    [SymbolType.Player] = new FallbackDictionary(Symbols.Player),
    [SymbolType.Empty] = new FallbackDictionary(Symbols.Empty),
    [SymbolType.Wall] = new FallbackDictionary(wallSymbols),
    [SymbolType.Start] = new FallbackDictionary(Symbols.Start),
    [SymbolType.End] = new FallbackDictionary(Symbols.End),
    [SymbolType.Path] = new FallbackDictionary(pathSymbols),
}.ToFrozenDictionary();

int mazeTemplateWidth = (Console.WindowWidth - 1) / 2;
int mazeTemplateHeight = (Console.WindowHeight - 1) / 2;
int minPathNodes = mazeTemplateWidth + mazeTemplateHeight;

RendererManager rendererManager = new(symbols, RendererType.FogOfWar);
MazeGenerator mazeGenerator = new(mazeTemplateWidth, mazeTemplateHeight, minPathNodes);

MazeGame mazeGame = new(rendererManager, mazeGenerator);

Random random = new();
mazeGame.Start(random);
