namespace ConsoleMaze.Enums
{
    [Flags]
    internal enum RenderUpdateFlags
    {
        None = 0,

        UpdateMaze = 0b01,
        UpdatePlayer = 0b10,

        All = 0b11
    }
}
