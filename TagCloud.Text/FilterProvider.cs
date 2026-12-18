using TagCloud.App.Interfaces;
using TagCloud.App.Model;
using TagCloud.Text.Interfaces;

namespace TagCloud.Text;

public class FilterProvider(IEnumerable<IWordFilter> filters) : IFilterProvider
{
    public IReadOnlyList<FilterInfo> GetAvailableFilters() => [.. filters.Select(filter => filter.Info)];
}