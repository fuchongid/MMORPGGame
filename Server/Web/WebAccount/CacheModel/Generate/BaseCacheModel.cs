using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using StackExchange.Redis;

public abstract class BaseCacheModel<TEntity, TKey>
{
    private readonly IDatabase _redis;
    private readonly string _keyPrefix;
    protected BaseDBModel<TEntity> DBModel { get; private set; }

    protected BaseCacheModel(IDatabase redis, BaseDBModel<TEntity> dbModel, string keyPrefix)
    {
        _redis = redis ?? throw new ArgumentNullException(nameof(redis));
        DBModel = dbModel ?? throw new ArgumentNullException(nameof(dbModel));
        _keyPrefix = keyPrefix;
    }

    public async Task<TEntity> GetAsync(TKey id)
    {
        var json = await _redis.StringGetAsync(_keyPrefix + id);
        return json.IsNullOrEmpty ? default(TEntity) : JsonConvert.DeserializeObject<TEntity>(json);
    }

    public Task<bool> SetAsync(TKey id, TEntity value, TimeSpan? expiry = null)
    {
        var redisExpiry = expiry.HasValue ? new Expiration(expiry.Value) : default(Expiration);
        return _redis.StringSetAsync(_keyPrefix + id, JsonConvert.SerializeObject(value), redisExpiry);
    }

    public Task<bool> DeleteAsync(TKey id)
    {
        return _redis.KeyDeleteAsync(_keyPrefix + id);
    }
}