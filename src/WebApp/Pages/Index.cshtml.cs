using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Distributed;
using System.Buffers.Binary;

namespace RedisExploration.Pages;

public class IndexModel : PageModel
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<IndexModel> _logger;
    private const string CacheKey = "Index:Number";

    public int CachedNumber { get; private set; }
    public bool IsFromCache { get; private set; }

    public IndexModel(IDistributedCache cache, ILogger<IndexModel> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task OnGet()
    {
        var existingBytes = await _cache.GetAsync(CacheKey);
        if (existingBytes is { Length: 4 })
        {
            CachedNumber = BinaryPrimitives.ReadInt32BigEndian(existingBytes);
            IsFromCache = true;
            _logger.LogInformation("Retrieved number {CachedNumber} from cache.", CachedNumber);
        }
        else
        {
            _logger.LogInformation("No cached number found. Generating a new one.");
            CachedNumber = Random.Shared.Next(0, 1_000_000);
            IsFromCache = false;
            var bytes = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(bytes, CachedNumber);
            await _cache.SetAsync(
                CacheKey,
                bytes,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
                });
            _logger.LogInformation("Generated and cached new number {CachedNumber}.", CachedNumber);
        }
    }
}
