public interface ICachableRequest
{
    string CacheKey { get; }
    int ExpirationMinutes { get; }
}
