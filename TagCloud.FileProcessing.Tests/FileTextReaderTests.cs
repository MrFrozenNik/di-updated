using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagCloud.FileProcessing.Interfaces;

namespace TagCloud.FileProcessing.Tests;

[TestFixture]
public class FileTextReaderTests
{
    [TestCase("words.txt", ".txt", TestName = "Text file")]
    [TestCase("words.TXT", ".txt", TestName = "Uppercase extension")]
    [TestCase("words.doc", ".doc", TestName = "Word document")]
    [TestCase("folder/words.v2.Docx", ".docx", TestName = "Mixed case and multiple dots")]
    [TestCase("words.md", ".md", TestName = "Custom format")]
    public async Task ReadAsync_ShouldUseMatchingReaderAndPassOriginalPath(string path, string extension)
    {
        // Arrange
        var otherReader = CreateReader(".csv");
        var matchingReader = CreateReader(extension);
        A.CallTo(() => matchingReader.ReadAsync(path)).Returns("текст");
        var reader = new FileTextReader([otherReader, matchingReader]);

        // Act
        var result = await reader.ReadAsync(path);

        // Assert
        result.Should().Be("текст");
        A.CallTo(() => matchingReader.ReadAsync(path)).MustHaveHappenedOnceExactly();
        A.CallTo(() => otherReader.ReadAsync(A<string>._)).MustNotHaveHappened();
    }

    [TestCase("words.pdf", TestName = "Unsupported format")]
    [TestCase("words", TestName = "Missing extension")]
    [TestCase("words.txt.zip", TestName = "Unsupported last extension")]
    public async Task ReadAsync_ShouldThrow_WhenFormatIsUnsupported(string path)
    {
        // Arrange
        var txtReader = CreateReader(".txt");
        var reader = new FileTextReader([txtReader]);

        // Act
        var action = () => reader.ReadAsync(path);

        // Assert
        await action.Should().ThrowAsync<NotSupportedException>();
        A.CallTo(() => txtReader.ReadAsync(A<string>._)).MustNotHaveHappened();
    }

    [TestCase(null, TestName = "Null path")]
    [TestCase("", TestName = "Empty path")]
    [TestCase("   ", TestName = "Blank path")]
    public async Task ReadAsync_ShouldThrow_WhenPathIsInvalid(string? path)
    {
        // Arrange
        var reader = new FileTextReader([CreateReader(".txt")]);

        // Act
        var action = () => reader.ReadAsync(path!);

        // Assert
        await action.Should().ThrowAsync<ArgumentException>().WithParameterName("path");
    }

    private static IFileFormatReader CreateReader(string extension)
    {
        var reader = A.Fake<IFileFormatReader>();
        A.CallTo(() => reader.Extension).Returns(extension);
        return reader;
    }
}
