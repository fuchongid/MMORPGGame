using LitJson;
using MySqlConnector;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography;
using Utils.FC;

public partial class AccountDBModel
{
    /// <summary>
    /// 用户注册
    /// </summary>
    /// <param name="userName">用户名</param>
    /// <param name="pwd">密码</param>
    /// <param name="channelId">渠道号</param>
    /// <returns></returns>
    public async Task<ReturnValue<int>> Register(string userName, string pwd, int channelId)
    {
        ReturnValue<int> returnValue = new ReturnValue<int>();
        //1.用户名是否存在
        //2.如果不存在，添加数据

        using (MySqlConnection conn = new MySqlConnection(DBConn.DBGameServer))
        {
            conn.Open();

            //开启事务：开启事务的目的是只打开一次数据库
            //MySqlTransaction trans = conn.BeginTransaction();
            List<AccountEntity> lst = await this.GetListWithTran("account", "Id", "UserName='" + userName + "'", map:Map);
            if (lst == null || lst.Count == 0)
            {
                //用户名不存在,可以注册
                AccountEntity account = new()
                {
                    UserName = userName,
                    //密码需要md5加密
                    Pwd = FCEncryptUtil.Md5(pwd),
                    ChannelId = channelId,
                    Status = 1,
                    LastLoginTime = DateTime.Now,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };

                int Id = await this.InsertAsync(account);
                returnValue.RetData = Id;

                //事务结束，提交事务
                //trans.Commit();
            }
            else
            {
                //用户名已存在
                returnValue.HasError = true;
                returnValue.ErrorMsg = "用户名已存在";
                //trans.Rollback();
            }
        }

        return returnValue;
    }

    /// <summary>
    /// 用户登录
    /// </summary>
    /// <param name="userName"></param>
    /// <param name="pwd"></param>
    /// <returns></returns>
    public async Task<ReturnValue<int>> Login(string userName, string pwd)
    {
        ReturnValue<int> returnValue = new ReturnValue<int>();
        //1.用户名是否存在
        //2.如果不存在，添加数据
        pwd = FCEncryptUtil.Md5(pwd);
        using (MySqlConnection conn = new MySqlConnection(DBConn.DBGameServer))
        {
            conn.Open();
            AccountEntity entity = await this.GetEntity("account", $"UserName='{ userName}' and Pwd='{pwd}'", map: Map);
            if (entity != null && entity.Id > 0)
            {
                returnValue.RetData = entity.Id;
            }
            else
            {
                //用户名不存在
                returnValue.HasError = true;
                returnValue.ErrorMsg = "账号或者密码错误";
                returnValue.RetData = 0;
            }
        }

        return returnValue;
    }
}
