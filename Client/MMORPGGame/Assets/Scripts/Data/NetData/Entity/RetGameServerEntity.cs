using System;

/// <summary>
/// 服务器表
/// </summary>
public class RetGameServerEntity
{
    /// <summary>
    /// 区服编号
    /// </summary>
    public int Id;

    /// <summary>
    /// 区服状态
    /// </summary>
    public int RunStatus;

    /// <summary>
    /// 是否推荐
    /// </summary>
    public bool IsCommand;

    /// <summary>
    /// 是否新服
    /// </summary>
    public bool IsNew;

    /// <summary>
    /// 区服名称
    /// </summary>
    public string Name;

    /// <summary>
    /// 区服Ip
    /// </summary>
    public string Ip;
    /// <summary>
    /// 区服端口号
    /// </summary>
    public int Port;
}