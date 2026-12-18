using FluentAssertions;
using Mystem.Net;
using NUnit.Framework;
using TagCloud.Text.Filters;

namespace TagCloud.Text.Tests;

[TestFixture]
public class SpeechTypeFilterTests
{
    [TestCase("PR", false, TestName = "Preposition")]
    [TestCase("CONJ", false, TestName = "Conjunction")]
    [TestCase("SPRO,ед,1-л=им", false, TestName = "Personal pronoun")]
    [TestCase("APRO=им,ед,муж", false, TestName = "Adjectival pronoun")]
    [TestCase("ADVPRO", false, TestName = "Pronominal adverb")]
    [TestCase("PART", false, TestName = "Particle")]
    [TestCase("INTJ", false, TestName = "Interjection")]
    [TestCase("ADV", true, TestName = "Adverb")]
    [TestCase(null, true, TestName = "Missing grammeme")]
    public void IsAllowed_ShouldFilterBySpeechType(string? grammeme, bool expected)
    {
        // Arrange
        var filter = new SpeechTypeFilter();
        var analysis = new MystemAnalysisResult { Grammeme = grammeme };
        var lemma = new MystemLemma("слово", [analysis]);

        // Act
        var result = filter.IsAllowed(lemma);

        // Assert
        result.Should().Be(expected);
    }

    [TestCaseSource(nameof(MissingAnalysisCases))]
    public void IsAllowed_ShouldAllowWord_WhenAnalysisIsUnavailable(MystemLemma lemma)
    {
        // Arrange
        var filter = new SpeechTypeFilter();

        // Act
        var result = filter.IsAllowed(lemma);

        // Assert
        result.Should().BeTrue();
    }

    private static IEnumerable<TestCaseData> MissingAnalysisCases()
    {
        yield return new TestCaseData(new MystemLemma("слово", null)).SetName("Missing analysis");
        yield return new TestCaseData(new MystemLemma("слово", [])).SetName("Empty analysis");
    }
}
