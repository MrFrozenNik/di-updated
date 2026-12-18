namespace TagCloud.Text.Interfaces;

public interface IWordCounter
{
    Dictionary<string, int> GetWeightedWords(string[] words);
}