using StackExchange.Redis;

public partial class RoleCacheModel : BaseCacheModel<RoleEntity, int>
{
    public RoleCacheModel(IDatabase redis) : base(redis, RoleDBModel.Instance, "role:") { }
}