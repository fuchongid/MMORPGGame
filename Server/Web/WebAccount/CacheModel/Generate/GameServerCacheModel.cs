using StackExchange.Redis;

public partial class GameServerCacheModel : BaseCacheModel<GameServerEntity, int>
{
    public GameServerCacheModel(IDatabase redis) : base(redis, GameServerDBModel.Instance, "game_server:") { }
}