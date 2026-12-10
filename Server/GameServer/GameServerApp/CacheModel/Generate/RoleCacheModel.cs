using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using StackExchange.Redis;

public class RoleCacheModel
{
    private readonly IDatabase _redis;
    private const string KeyPrefix = "role:";

    public RoleCacheModel(IDatabase redis)
    {
        _redis = redis;
    }

    public async Task<RoleEntity> GetAsync(int id)
    {
        var json = await _redis.StringGetAsync(KeyPrefix + id);
        return json.IsNullOrEmpty ? null : JsonConvert.DeserializeObject<RoleEntity>(json);
    }

    public Task<bool> SetAsync(int id, RoleEntity value, TimeSpan? expiry = null)
    {
        var redisExpiry = expiry.HasValue ? new Expiration(expiry.Value) : default(Expiration);
        return _redis.StringSetAsync(KeyPrefix + id, JsonConvert.SerializeObject(value), redisExpiry);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _redis.KeyDeleteAsync(KeyPrefix + id);
    }
}