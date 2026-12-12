namespace TagCloud.Text;

using System.Drawing;
using Mystem.Net;
using SkiaSharp;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

public class HunspellParser : ITagWordParser
{
    private const int BaseFontSize = 14;
    private const int WeightStep = 4;

    public async Task<IReadOnlyList<TagWord>> Parse(string text, string font)
    {
        var weightedWords = await GetWeightedWordsAsync(text);

        using var typeFace = SKTypeface.FromFamilyName(font);

        var words = new List<TagWord>();
        foreach (var weightedWord in weightedWords)
        {
            var fontSize = BaseFontSize + (WeightStep * weightedWord.Value);

            using var skFont = new SKFont(typeFace, fontSize);

            skFont.MeasureText(weightedWord.Key, out var bounds);
            var size = new Size((int)(Math.Ceiling(bounds.Width) + 1), (int)Math.Ceiling(bounds.Height) + 1);
            words.Add(new TagWord(weightedWord.Key, size, fontSize));
        }

        return words;
    }

    private static async Task<Dictionary<string, int>> GetWeightedWordsAsync(string text)
    {
        var weightedWords = new Dictionary<string, int>();

        var words = text.Split(' ');

        using var mystem = new Mystem();
        var lemmas = await mystem.Mystem.Lemmatize(text);

        foreach (var lemma in lemmas)
        {
            if (!weightedWords.TryAdd(lemma, 1))
            {
                weightedWords[lemma] += 1;
            }
        }

        return weightedWords;
    }
}