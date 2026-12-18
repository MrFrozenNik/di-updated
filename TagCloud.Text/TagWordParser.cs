using System.Globalization;
using Mystem.Net;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text;

public class TagWordParser(ILemmatizer lemmatizer, IWordCounter wordCounter, IEnumerable<IWordFilter> filters)
    : ITagWordParser
{
    public async Task<IReadOnlyList<TagWord>> GetTagWordsAsync(string text, TextSettings settings)
    {
        var singleLineText = ToSingleLine(text);
        var lowerText = singleLineText.ToLower(CultureInfo.GetCultureInfo("ru-RU"));

        var lemmas = await lemmatizer.AnalyzeToLemmasAsync(lowerText);

        var filteredWords = FilterWords(settings, lemmas);

        var weightedWords = wordCounter.GetWeightedWords(filteredWords);

        return [.. weightedWords.Select(weightedWord => new TagWord(weightedWord.Key, weightedWord.Value))];
    }

    private static string ToSingleLine(string text) =>
        string.IsNullOrEmpty(text) ? string.Empty : text.ReplaceLineEndings(" ");

    private string[] FilterWords(TextSettings settings, MystemLemma[] lemmas)
    {
        var activatedFilters = filters.Where(filter => settings.EnabledFilters.Contains(filter.Info.Id)).ToArray();
        var filteredWords = lemmas
            .Where(lemma => !string.IsNullOrWhiteSpace(lemma.Text))
            .Where(lemma => activatedFilters.All(filter => filter.IsAllowed(lemma)))
            .Select(lemma => lemma.AnalysisResults?.FirstOrDefault().Lexeme is { Length: > 0 } lex ? lex : lemma.Text)
            .ToArray();
        return filteredWords;
    }
}