using Mystem.Net;
using TagCloud.App.Model;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text.Filters;

public class ShortWordFilter : IWordFilter
{
    public FilterInfo Info { get; } = new("short", "Исключить односимвольные слова");

    public bool IsAllowed(MystemLemma lemma) => lemma.Text.Length > 1;
}