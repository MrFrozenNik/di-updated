using Mystem.Net;
using TagCloud.App.Model;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text.Filters;

internal class SpeechTypeFilter : IWordFilter
{
    private static readonly IReadOnlyList<string> ExcludedSpeechTypes =
        ["PR", "CONJ", "SPRO", "APRO", "ADVPRO", "PART", "INTJ"];

    public FilterInfo Info { get; } = new("speech_type",
        "Исключать предлоги, союзы, частицы, междометия, местоимения: существительные, прилагательные, наречия");

    public bool IsAllowed(MystemLemma lemma)
    {
        var speechType = lemma.AnalysisResults?.FirstOrDefault().Grammeme?.Split(',', '=')[0];
        return !ExcludedSpeechTypes.Contains(speechType ?? string.Empty);
    }
}