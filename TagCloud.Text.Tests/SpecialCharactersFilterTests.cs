using FluentAssertions;
using Mystem.Net;
using NUnit.Framework;
using TagCloud.Text.Filters;

namespace TagCloud.Text.Tests;

[TestFixture]
public class SpecialCharactersFilterTests
{
    [TestCase("Привет", true, TestName = "Cyrillic letters")]
    [TestCase("Ёжик", true, TestName = "Letter Ё")]
    [TestCase("Hello", true, TestName = "Latin letters")]
    [TestCase("123", true, TestName = "Digits")]
    [TestCase("дом42", true, TestName = "Letters and digits")]
    [TestCase("кто-то", true, TestName = "Hyphenated word")]
    [TestCase("Ростов-на-Дону", true, TestName = "Multiple hyphens")]
    [TestCase("-слово", false, TestName = "Leading hyphen")]
    [TestCase("слово-", false, TestName = "Trailing hyphen")]
    [TestCase("кто--то", false, TestName = "Double hyphen")]
    [TestCase("привет!", false, TestName = "Punctuation")]
    [TestCase("два слова", false, TestName = "Space")]
    [TestCase("слово\n", false, TestName = "Trailing newline")]
    [TestCase("", false, TestName = "Empty word")]
    public void IsAllowed_ShouldFilterByCharacters(string text, bool expected)
    {
        // Arrange
        var filter = new SpecialCharactersFilter();
        var lemma = new MystemLemma(text, []);

        // Act
        var result = filter.IsAllowed(lemma);

        // Assert
        result.Should().Be(expected);
    }
}
