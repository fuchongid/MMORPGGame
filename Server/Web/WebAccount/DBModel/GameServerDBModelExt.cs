public partial class GameServerDBModel
{
    /// <summary>
    /// 获取区服页签
    /// </summary>
    /// <returns></returns>
    public async Task<List<RetGameServerPageEntity>> GetGameServerPageList()
    {
        List<RetGameServerPageEntity> lst = new List<RetGameServerPageEntity>();

        //获取所有服务器数据
        List<GameServerEntity> gameServerList = await this.GetAllAsync();
        int pageIdx = 0;
        for (int i = 0; i < gameServerList.Count; i++)
        {
            //10个一组的第一个
            if (i % 10 == 0)
            {
                RetGameServerPageEntity retEntity = new RetGameServerPageEntity();
                retEntity.PageIndex = ++pageIdx;
                string firstId = gameServerList[i].Id.ToString();

                int lastIdx = i + 9;
                lastIdx = lastIdx > gameServerList.Count - 1 ? gameServerList.Count - 1 : lastIdx;
                string lastId = gameServerList[lastIdx].Id.ToString();

                retEntity.PageName = $"{firstId} - {lastId}服";
                lst.Add(retEntity);
            }
        }

        return lst.OrderByDescending(p => p.PageIndex).ToList();

    }

    /// <summary>
    /// 获取当前页的区服数据
    /// </summary>
    /// <param name="pageIdx"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public async Task<List<RetGameServerEntity>> GetGameServerList(int pageIdx, int pageSize = 10)
    {
        List<RetGameServerEntity> retList = new List<RetGameServerEntity>();
        List<GameServerEntity> lstEntity;

        if (pageIdx == 0)
        {
            //推荐服务器
            //新区  玩家有账号的区
            lstEntity = await this.GetPageAsync(3, 1, false);
        }
        else
        {
            //查询页
            lstEntity = await this.GetPageAsync(pageSize, pageIdx - 1, false);
        }

        for (int i = 0; i < lstEntity.Count; i++)
        {
            RetGameServerEntity retEntity = new()
            {
                Id = lstEntity[i].Id,
                RunStatus = lstEntity[i].RunStatus,
                IsCommand = lstEntity[i].IsCommand,
                IsNew = lstEntity[i].IsNew,
                Name = lstEntity[i].Name,
                Ip = lstEntity[i].Ip,
                Port = lstEntity[i].Port
            };
            retList.Add(retEntity);
        }

        return retList.OrderByDescending(p => p.Id).ToList();

    }
}

