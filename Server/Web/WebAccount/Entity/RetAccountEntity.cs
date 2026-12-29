using System;

/// <summary>
/// 角色表
/// </summary>
public class RetAccountEntity
{
    public async Task<int> SetRetAccountEntity(AccountEntity accEntity)
    {
        Id = accEntity.Id;
        UserName = accEntity.UserName;
        YuanBao = accEntity.Money;
        LastServerId = accEntity.LastLoginServerId;
        LastServerName = accEntity.LastLoginServerName;

        if(LastServerId == null ||  LastServerId == 0)
        {
            //首次登录
            List<GameServerEntity> gsList = await GameServerDBModel.Instance.GetListWithTran("*", $"", isDesc:true);
            if(gsList != null && gsList.Count > 0)
            {
                LastServerId = gsList[0].Id;
                LastServerName = gsList[0].Name;
                LastServerIP = gsList[0].Ip;
                LastServerPort = gsList[0].Port;
            }

        }
        else
        {
            GameServerEntity gsEntity = await GameServerDBModel.Instance.GetEntity($"Id='{LastServerId}'");
            if (gsEntity != null)
            {
                LastServerIP = gsEntity.Ip;
                LastServerPort = gsEntity.Port;
            }
        }

        return 0;
            
    }


    /// <summary>
    /// Id
    /// </summary>
    public int Id { get; set; }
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
    public int? YuanBao { get; set; }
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