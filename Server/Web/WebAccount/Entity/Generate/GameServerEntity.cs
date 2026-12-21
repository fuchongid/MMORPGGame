using System;

public class GameServerEntity
{
    public int Id { get; set; }
    public int? Status { get; set; }
    public bool? RunStatus { get; set; }
    public bool? IsCommand { get; set; }
    public bool? IsNew { get; set; }
    public string Name { get; set; }
    public string Ip { get; set; }
    public int? Port { get; set; }
    public DateTime? CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
}