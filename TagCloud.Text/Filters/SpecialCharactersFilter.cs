using System.Text.RegularExpressions;
using Mystem.Net;
using TagCloud.App.Model;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text.Filters;

internal class SpecialCharactersFilter : IWordFilter
{
    public FilterInfo Info { get; } = new("special_chars", "Исключать спецсимволы");

    public bool IsAllowed(MystemLemma lemma) =>
        Regex.IsMatch(lemma.Text, @"\A[а-яА-ЯёЁa-zA-Z\p{Nd}]+(?:-[а-яА-ЯёЁa-zA-Z\p{Nd}]+)*\z");
}