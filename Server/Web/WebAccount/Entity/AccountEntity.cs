namespace WebAccount.Entity
{
    /// <summary>
    /// 账户信息实体
    /// </summary>
    public class AccountEntity
    {
        public int Id { get; set; }
        /** 所有string类型需要加上?可空 */
        public string? UserName { get; set; }
        public string? Pwd { get; set; }
        public int YuanBao { get; set; }
        public int LastServerId { get; set; }
        public string? LastServerName { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }


    }
}
