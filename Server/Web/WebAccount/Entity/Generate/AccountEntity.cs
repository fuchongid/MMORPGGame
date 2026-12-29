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
    /// 最近登录的服务器id
    /// </summary>
    public int? LastLoginServerId { get; set; }
    /// <summary>
    /// 最近登录的服务器名称
    /// </summary>
    public string LastLoginServerName { get; set; }
    /// <summary>
    /// 最近登录的时间
    /// </summary>
    public DateTime? LastLoginServerTime { get; set; }
    /// <summary>
    /// 最近登录的角色ID
    /// </summary>
    public int? LastLoginRoleId { get; set; }
    /// <summary>
    /// 最近登录的角色名称
    /// </summary>
    public string LastLoginRoleNickName { get; set; }
    /// <summary>
    /// 最近登录的角色职业ID
    /// </summary>
    public int? LastLoginRoleJobId { get; set; }
    /// <summary>
    /// 设备标识符
    /// </summary>
    public string DeviceIdentifier { get; set; }
    /// <summary>
    /// 设备型号
    /// </summary>
    public string DeviceModel { get; set; }
    /// <summary>
    /// 账号创建时间
    /// </summary>
    public DateTime? CreateTime { get; set; }
    /// <summary>
    /// 账号最后一次更新时间
    /// </summary>
    public DateTime? UpdateTime { get; set; }
}