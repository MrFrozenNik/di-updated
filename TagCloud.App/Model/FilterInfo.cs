namespace TagCloud.App.Model;

public record struct FilterInfo(string Id, string Name);

public record struct TextSettings(IReadOnlySet<string> EnabledFilters);