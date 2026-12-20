using Microsoft.Extensions.Caching.Memory;

namespace Homework9.Caching;

public sealed class BookCatalogCache : IDisposable
{
    public MemoryCache Cache { get; } = new(new MemoryCacheOptions
    {
        SizeLimit = 100
    });

    public void Dispose()
    {
        Cache.Dispose();
    }
}
