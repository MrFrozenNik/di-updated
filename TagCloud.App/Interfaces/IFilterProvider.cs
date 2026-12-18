using TagCloud.App.Model;

namespace TagCloud.App.Interfaces;

public interface IFilterProvider
{
    IReadOnlyList<FilterInfo> GetAvailableFilters();
}