using Mystem.Net;
using TagCloud.App.Model;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text.Filters;

internal class DigitFilter : IWordFilter
{
    public FilterInfo Info { get; } = new("digits", "Исключить слова с цифрами");

    public bool IsAllowed(MystemLemma lemma) => !lemma.Text.Any(char.IsDigit);
}