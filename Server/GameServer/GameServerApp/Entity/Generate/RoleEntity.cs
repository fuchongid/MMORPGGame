using System;

public class RoleEntity
{
    public int Id { get; set; }
    public bool? Status { get; set; }
    public string NickName { get; set; }
    public int? JobId { get; set; }
    public DateTime? CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
}