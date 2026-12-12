namespace TagCloud.Text;

using System.Drawing;
using System.Globalization;
using Mystem.Net;
using SkiaSharp;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;

public class HunspellParser : ITagWordParser
{
    private const int BaseFontSize = 14;
    private const int WeightStep = 4;

    public async Task<IReadOnlyList<TagWord>> GetTagWordsAsync(string text, string font)
    {
        var lowerText = text.ToLower(CultureInfo.GetCultureInfo("ru-RU"));

        var cleanedWords = await NormalizeTextToLemmasAsync(lowerText);

        var weightedWords = GetWeightedWords(cleanedWords);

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

    private static Dictionary<string, int> GetWeightedWords(string[] words)
    {
        var weightedWords = new Dictionary<string, int>();

        foreach (var lemma in words)
        {
            if (!weightedWords.TryAdd(lemma, 1))
            {
                weightedWords[lemma] += 1;
            }
        }

        return weightedWords;
    }

    private static async Task<string[]> NormalizeTextToLemmasAsync(string text)
    {
        using var mystem = new Mystem();
        var lemmas = await mystem.Mystem.Lemmatize(text);

        // убирание скучных слов, избирание частей речи и прочее предлагается реализовать вот здесь

        return lemmas;
    }
}