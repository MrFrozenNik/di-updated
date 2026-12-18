using Mystem.Net;

namespace TagCloud.Text.Interfaces;

public interface ILemmatizer
{
    Task<MystemLemma[]> AnalyzeToLemmasAsync(string text);
}