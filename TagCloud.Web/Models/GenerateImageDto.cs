using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TagCloud.App.Model;

namespace TagCloud.Web.Models;

public class GenerateImageDto
{
    [Required]
    public required IFormFile File { get; set; }

    public HashSet<string> Filters { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    [Required]
    [MinLength(1)]
    public List<LayouterSettingsDto> AlgSettings { get; set; } = [];

    public int? Width { get; set; }
    public int? Height { get; set; }

    public string[] Colors { get; set; } = ["#000000"];

    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Font { get; set; } = "Arial";

    [DefaultValue(14)]
    public int BaseFontSize { get; set; } = 14;

    [DefaultValue(8)]
    public int WeightStep { get; set; } = 8;

    [DefaultValue(2)]
    public int WordPadding { get; set; } = 2;
}