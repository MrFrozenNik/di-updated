using FluentAssertions;
using NUnit.Framework;

namespace TagCloud.Text.Tests;

[TestFixture]
public class WordCounterTests
{
    [TestCaseSource(nameof(WordCountCases))]
    public void GetWeightedWords_ShouldCountEachDistinctWord(string[] words, Dictionary<string, int> expected)
    {
        // Arrange
        var counter = new WordCounter();

        // Act
        var result = counter.GetWeightedWords(words);

        // Assert
        result.Should().BeEquivalentTo(expected);
    }

    private static IEnumerable<TestCaseData> WordCountCases()
    {
        yield return new TestCaseData(
                Array.Empty<string>(),
                new Dictionary<string, int>())
            .SetName("Empty input");
        yield return new TestCaseData(
                new[] { "кот", "пёс" },
                new Dictionary<string, int> { ["кот"] = 1, ["пёс"] = 1 })
            .SetName("Unique words");
        yield return new TestCaseData(
                new[] { "кот", "кот", "кот" },
                new Dictionary<string, int> { ["кот"] = 3 })
            .SetName("One repeated word");
        yield return new TestCaseData(
                new[] { "кот", "пёс", "кот", "ёж", "пёс", "кот" },
                new Dictionary<string, int> { ["кот"] = 3, ["пёс"] = 2, ["ёж"] = 1 })
            .SetName("Mixed frequencies");
    }
}