using System;

/// <summary>
/// 服务器表
/// </summary>
public class GameServerEntity
{
    /// <summary>
    /// 编号
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 0=维护  1=流畅 2=爆满
    /// </summary>
    public int? Status { get; set; }
    /// <summary>
    /// RunStatus
    /// </summary>
    public int? RunStatus { get; set; }
    /// <summary>
    /// IsCommand
    /// </summary>
    public bool? IsCommand { get; set; }
    /// <summary>
    /// IsNew
    /// </summary>
    public bool? IsNew { get; set; }
    /// <summary>
    /// Name
    /// </summary>
    public string Name { get; set; }
    /// <summary>
    /// Ip
    /// </summary>
    public string Ip { get; set; }
    /// <summary>
    /// Port
    /// </summary>
    public int? Port { get; set; }
    /// <summary>
    /// CreateTime
    /// </summary>
    public DateTime? CreateTime { get; set; }
    /// <summary>
    /// UpdateTime
    /// </summary>
    public DateTime? UpdateTime { get; set; }
}