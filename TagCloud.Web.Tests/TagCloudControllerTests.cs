using System.Collections;
using System.Net;
using System.Text;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;

namespace TagCloud.Web.Tests;

[TestFixture]
public class TagCloudControllerTests
{
    private const string GenerateUrl = "/tagcloud/generate";
    private static readonly string[] Filters = ["speech_type", "short", "digits", "english", "special_chars"];
    private static readonly string[] Colors = ["#003153", "#6A5ACD", "#42AAFF"];

    private static readonly string[] InvalidFormatParameters =
    [
        "Width",
        "Height",
        "BaseFontSize",
        "WeightStep",
        "WordPadding",
        "AlgSettings[0].SearchStepPixels",
        "AlgSettings[0].TurnSpacingDivisor",
    ];

    private WebApplicationFactory<Program> factory = null!;
    private HttpClient client = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        factory = new WebApplicationFactory<Program>();
        client = factory.CreateClient();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        client.Dispose();
        factory.Dispose();
    }

    [TestCaseSource(nameof(GenerateOkCases))]
    public async Task Generate_ReturnsOkAsync(IReadOnlyList<KeyValuePair<string, string>> fields)
    {
        // Arrange
        using var form = new MultipartFormDataContent();
        form.Add(CreateFile(), "File", "words.txt");

        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }

        // Act
        using var response = await client.PostAsync(GenerateUrl, form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [TestCaseSource(nameof(BadRequestCases))]
    public async Task Generate_ReturnBadRequestAsync(bool withFile, IReadOnlyList<KeyValuePair<string, string>> fields)
    {
        // Arrange
        using var form = new MultipartFormDataContent();
        if (withFile)
        {
            form.Add(CreateFile(), "File", "words.txt");
        }

        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }


        // Act
        using var response = await client.PostAsync(GenerateUrl, form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task GetFilters_ReturnsOkAsync()
    {
        // Arrange+Act
        using var response = await client.GetAsync("/filters");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static KeyValuePair<string, string> Field(string key, string value) => new(key, value);

    private static List<KeyValuePair<string, string>> Fields(params (string Key, string Value)[] pairs) =>
        [.. pairs.Select(p => new KeyValuePair<string, string>(p.Key, p.Value))];

    private static IEnumerable BadRequestCases()
    {
        yield return new TestCaseData(true, Fields()).SetName("When Algorithm Settings Missing");

        yield return new TestCaseData(false, Fields()).SetName("When all params missing");

        yield return new TestCaseData(false, Fields(("AlgSettings[0].CellSize", "5")))
            .SetName("When file missing");
        foreach (var parameter in InvalidFormatParameters)
        {
            yield return new TestCaseData(
                    true,
                    Fields(("AlgSettings[0].CellSize", "5"), (parameter, "invalid")))
                .SetName($"When Parameter {parameter} has invalid format");
        }
    }


    private static IEnumerable GenerateOkCases()
    {
        var all = new List<KeyValuePair<string, string>>
            {
                new("AlgSettings[0].CellSize", "5"),
                new("AlgSettings[0].SearchStepPixels", "1"),
                new("AlgSettings[0].TurnSpacingDivisor", "2"),
                new("Width", "508"),
                new("Height", "429"),
                new("Font", "Arial"),
                new("BaseFontSize", "14"),
                new("WeightStep", "8"),
                new("WordPadding", "2"),
            }
            .Concat(Colors.Select(c => new KeyValuePair<string, string>("Colors", c)))
            .Concat(Filters.Select(f => new KeyValuePair<string, string>("Filters", f)))
            .ToList();

        yield return new TestCaseData(all)
            .SetName("When all params are passed");

        yield return new TestCaseData(new List<KeyValuePair<string, string>>
        {
            new("AlgSettings[0].CellSize", "5"),
        }).SetName("When only required params are passed");
    }

    private static ByteArrayContent CreateFile()
    {
        const string text = "Веб-разработка это создание сайтов и приложений, которыми мы пользуемся каждый день.";

        return new ByteArrayContent(Encoding.UTF8.GetBytes(text));
    }
}