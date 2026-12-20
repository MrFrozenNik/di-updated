using System.Drawing;
using System.IO.Compression;
using Autofac;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TagCloud.App.Interfaces;
using TagCloud.App.Model;
using TagCloud.Composition;
using TagCloud.Web.Models;

namespace TagCloud.Web.Controllers;

[ApiController]
public class TagCloudController(IMapper mapper) : ControllerBase
{
    [HttpPost("/tagcloud/generate")]
    public async Task<IActionResult> GenerateAsync([FromForm] GenerateImageDto dto)
    {
        var textSettings = new TextSettings(dto.Filters);
        Size? imageSize = dto is { Width: not null, Height: not null }
            ? new Size(dto.Width.Value, dto.Height.Value)
            : null;
        var renderSettings = new RenderSettings(dto.Font, dto.Colors, imageSize, dto.BaseFontSize, dto.WeightStep, dto.WordPadding);

        await using var container = ContainerFactory.CreateBaseBuilder().Build();
        await using var stream = dto.File.OpenReadStream();
        var text = await container.Resolve<IFileTextReader>().ReadAsync(stream, dto.File.FileName);
        var generator = container.Resolve<TagCloudGenerator>();

        var algSettings = mapper.Map<LayouterSettings[]>(dto.AlgSettings);
        var results = await generator.GenerateAsync(text, textSettings, renderSettings, algSettings);

        using var zipStream = new MemoryStream();
        await using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
        {
            for (var i = 0; i < results.Count; i++)
            {
                var entry = archive.CreateEntry($"tagcloud_{i + 1}.png");
                await using var entryStream = await entry.OpenAsync();
                await entryStream.WriteAsync(results[i]);
            }
        }

        return File(zipStream.ToArray(), "application/zip", "tagclouds.zip");
    }

    [HttpGet("/filters")]
    public IActionResult GetFilters()
    {
        using var container = ContainerFactory.CreateBaseBuilder().Build();
        var provider = container.Resolve<IFilterProvider>();

        return Ok(provider.GetAvailableFilters());
    }
}