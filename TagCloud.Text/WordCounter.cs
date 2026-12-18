using TagCloud.Text.Interfaces;

namespace TagCloud.Text;

internal class WordCounter : IWordCounter
{
    public Dictionary<string, int> GetWeightedWords(string[] words)
        => words.CountBy(word => word).ToDictionary();
}