using System;

/// <summary>
/// 角色表
/// </summary>
public class RetAccountEntity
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
    /// 最近登录的服务器id
    /// </summary>
    public int? LastServerId { get; set; }
    /// <summary>
    /// 最近登录的服务器名称
    /// </summary>
    public string LastServerName { get; set; }
    /// <summary>
    /// 最后登录的服务器IP
    /// </summary>
    public string LastServerIP { get; set; }
    /// <summary>
    /// 最后登录的服务器端口号
    /// </summary>
    public int? LastServerPort { get; set; }

    /// <summary>
    /// 账号创建时间
    /// </summary>
    public DateTime? CreateTime { get; set; }
    /// <summary>
    /// 账号最后一次更新时间
    /// </summary>
    public DateTime? UpdateTime { get; set; }
}