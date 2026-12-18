using Mystem.Net;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text;

public class StringLemmatizer : ILemmatizer
{
    public async Task<MystemLemma[]> AnalyzeToLemmasAsync(string text)
    {
        using var mystem = new Mystem.Net.Mystem();
        var lemmas = await mystem.Mystem.Analyze(text);
        return lemmas;
    }
}