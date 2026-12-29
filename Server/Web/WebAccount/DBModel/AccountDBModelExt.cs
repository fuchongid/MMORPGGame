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
    public async Task<ReturnValue<int>> Register(string userName, string pwd, int channelId, string deviceIdentifier, string deviceModel)
    {
        ReturnValue<int> returnValue = new ReturnValue<int>();
        //1.用户名是否存在
        //2.如果不存在，添加数据

        using (MySqlConnection conn = new MySqlConnection(DBConn.DBGameServer))
        {
            conn.Open();

            //开启事务：开启事务的目的是只打开一次数据库
            //MySqlTransaction trans = conn.BeginTransaction();
            List<AccountEntity> lst = await this.GetListWithTran("Id", "UserName='" + userName + "'");
            if (lst == null || lst.Count == 0)
            {
                //用户名不存在,可以注册
                AccountEntity account = new()
                {
                    UserName = userName,
                    //密码需要md5加密
                    Pwd = EncryptUtil.Md5(pwd),
                    ChannelId = channelId,
                    DeviceIdentifier = deviceIdentifier,
                    DeviceModel = deviceModel,
                    Status = 1,
                    LastLoginServerTime = DateTime.Now,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };

                int Id = await this.InsertAsync(account);
                returnValue.Data = Id;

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
    public async Task<ReturnValue<int>> Login(string userName, string pwd, string deviceIdentifier, string deviceModel)
    {
        ReturnValue<int> returnValue = new ReturnValue<int>();
        //1.用户名是否存在
        //2.如果不存在，添加数据
        pwd = EncryptUtil.Md5(pwd);
        using (MySqlConnection conn = new MySqlConnection(DBConn.DBGameServer))
        {
            conn.Open();
            AccountEntity entity = await this.GetEntity("account", $"UserName='{ userName}' and Pwd='{pwd}'", map: Map);
            if (entity != null && entity.Id > 0)
            {

                entity.DeviceIdentifier = deviceIdentifier;
                entity.DeviceModel = deviceModel;
                //登录成功之后重新更新一下设备数据
                this.UpdateAsync(entity);

                returnValue.Data = entity.Id;
            }
            else
            {
                //用户名不存在
                returnValue.HasError = true;
                returnValue.ErrorMsg = "账号或者密码错误";
                returnValue.Data = 0;
            }
        }

        return returnValue;
    }
}
