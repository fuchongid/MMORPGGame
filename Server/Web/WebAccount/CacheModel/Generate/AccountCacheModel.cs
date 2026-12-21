using StackExchange.Redis;

public partial class AccountCacheModel : BaseCacheModel<AccountEntity, int>
{
    public AccountCacheModel(IDatabase redis) : base(redis, AccountDBModel.Instance, "account:") { }
}