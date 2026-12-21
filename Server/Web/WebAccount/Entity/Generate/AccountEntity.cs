using System;

/// <summary>
/// 角色表
/// </summary>
public class AccountEntity
{
    /// <summary>
    /// Id
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public int? Status { get; set; }
    /// <summary>
    /// 用户名称
    /// </summary>
    public string UserName { get; set; }
    /// <summary>
    /// 用户密码
    /// </summary>
    public string Pwd { get; set; }
    /// <summary>
    /// 手机号
    /// </summary>
    public string Mobile { get; set; }
    /// <summary>
    /// 邮箱地址
    /// </summary>
    public string Mail { get; set; }
    /// <summary>
    /// 金币数量
    /// </summary>
    public int? Money { get; set; }
    /// <summary>
    /// 平台Id
    /// </summary>
    public int? ChannelId { get; set; }
    /// <summary>
    /// LastServerId
    /// </summary>
    public int? LastServerId { get; set; }
    /// <summary>
    /// LastServerName
    /// </summary>
    public string LastServerName { get; set; }
    /// <summary>
    /// LastLoginTime
    /// </summary>
    public DateTime? LastLoginTime { get; set; }
    /// <summary>
    /// LastLoginRoleId
    /// </summary>
    public int? LastLoginRoleId { get; set; }
    /// <summary>
    /// LastLoginRoleNickName
    /// </summary>
    public string LastLoginRoleNickName { get; set; }
    /// <summary>
    /// LastLoginRoleJobId
    /// </summary>
    public int? LastLoginRoleJobId { get; set; }
    /// <summary>
    /// CreateTime
    /// </summary>
    public DateTime? CreateTime { get; set; }
    /// <summary>
    /// UpdateTime
    /// </summary>
    public DateTime? UpdateTime { get; set; }
}