using ConsoleMaze.Enums;

namespace ConsoleMaze.Classes.MazeGeneration
{
    internal class MazeNode
    {
        public SymbolType SymbolType { get; set; }
        public bool IsVisited { get; set; }

        public static MazeNode CreateVisited(SymbolType symbolType) =>
            new(symbolType, true);
        public static MazeNode CreateUnvisited(SymbolType symbolType) =>
            new(symbolType, false);
        
        private MazeNode(SymbolType symbolType, bool isVisited) =>
            (SymbolType, IsVisited) = (symbolType, isVisited);
    }
}
