using Mystem.Net;
using TagCloud.App.Model;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text.Filters;

internal class EnglishWordFilter : IWordFilter
{
    public FilterInfo Info { get; } = new("english", "Исключить английские слова");

    public bool IsAllowed(MystemLemma lemma) => !lemma.Text.Any(char.IsAsciiLetter);
}