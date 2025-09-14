using System.Collections.Frozen;

namespace ConsoleMaze.Classes
{
    internal class FallbackDictionary
    {
        private FrozenDictionary<int, char> Values { get; }

        public int MaxKey => Values.Keys.Max();

        public FallbackDictionary(char symbol) =>
            Values = new Dictionary<int, char> { [0] = symbol }.ToFrozenDictionary();
        public FallbackDictionary(IDictionary<int, char> values) =>
            Values = values.ToFrozenDictionary();

        public char this[int index]
        {
            get
            {
                int key = Values.Keys.Where(key => key <= index).Max();
                return Values[key];
            }
        }

    }
}
