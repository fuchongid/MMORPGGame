using System;

/// <summary>
/// 服务器表
/// </summary>
public class RetGameServerEntity
{
    /// <summary>
    /// 区服编号
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 区服状态
    /// </summary>
    public int? RunStatus { get; set; }

    /// <summary>
    /// 是否推荐
    /// </summary>
    public bool? IsCommand { get; set; }

    /// <summary>
    /// 是否新服
    /// </summary>
    public bool? IsNew { get; set; }

    /// <summary>
    /// 区服名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 区服Ip
    /// </summary>
    public string? Ip { get; set; }
    /// <summary>
    /// 区服端口号
    /// </summary>
    public int? Port { get; set; }
}