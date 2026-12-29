using System;

/// <summary>
/// 角色表
/// </summary>
public class RoleEntity
{
    /// <summary>
    /// Id
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 角色状态
    /// </summary>
    public bool? Status { get; set; }
    /// <summary>
    /// 账号ID
    /// </summary>
    public int? AccountId { get; set; }
    /// <summary>
    /// 角色ID
    /// </summary>
    public int? JobId { get; set; }
    /// <summary>
    /// 角色昵称
    /// </summary>
    public string NickName { get; set; }
    /// <summary>
    /// 角色性别
    /// </summary>
    public bool? Sex { get; set; }
    /// <summary>
    /// 角色等级
    /// </summary>
    public int? Level { get; set; }
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreateTime { get; set; }
    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdateTime { get; set; }
}