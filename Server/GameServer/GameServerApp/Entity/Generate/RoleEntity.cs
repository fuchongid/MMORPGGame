using System;

/// <summary>
/// role
/// </summary>
public class RoleEntity
{
    /// <summary>
    /// Id
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Status
    /// </summary>
    public bool? Status { get; set; }
    /// <summary>
    /// AccountId
    /// </summary>
    public int? AccountId { get; set; }
    /// <summary>
    /// JobId
    /// </summary>
    public int? JobId { get; set; }
    /// <summary>
    /// NickName
    /// </summary>
    public string NickName { get; set; }
    /// <summary>
    /// Sex
    /// </summary>
    public bool? Sex { get; set; }
    /// <summary>
    /// Level
    /// </summary>
    public int? Level { get; set; }
    /// <summary>
    /// CreateTime
    /// </summary>
    public DateTime? CreateTime { get; set; }
    /// <summary>
    /// UpdateTime
    /// </summary>
    public DateTime? UpdateTime { get; set; }
}