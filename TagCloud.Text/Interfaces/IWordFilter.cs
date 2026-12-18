using Mystem.Net;
using TagCloud.App.Model;

namespace TagCloud.Text.Interfaces;

public interface IWordFilter
{
    FilterInfo Info { get; }

    bool IsAllowed(MystemLemma lemma);
}