using LitJson;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Utils.FC;

namespace WebAccount.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        //[FromBody] 就是“从请求体读 JSON，反序列化成这个实体”
        [HttpPost]
        public async Task<ReturnValue<RetAccountEntity>>? Post([FromBody] RequestAccountEntity entity)
        {
            if (entity == null)
                return null;

            ReturnValue<int> ret = new ReturnValue<int>();

            ReturnValue<RetAccountEntity> returnValue = new ReturnValue<RetAccountEntity>();
            RetAccountEntity retEntity = new RetAccountEntity();
            
            //安全验证
            //1.判断时间戳：超过3秒，直接超时，返回错误
            if (TimeUtil.GetTimestamp() - entity.t > 3)
            {
                returnValue.HasError = true;
                returnValue.ErrorMsg = "请求无效";
                return returnValue;
            }
            //2.验证签名
            string signServer = EncryptUtil.Md5(string.Format("{0}:{1}", entity.t, entity.deviceIdentifier));
            if(!signServer.Equals(entity.sign, StringComparison.CurrentCultureIgnoreCase))
            {
                returnValue.HasError = true;
                returnValue.ErrorMsg = "请求无效";
                return returnValue;
            }

            try
            {
                if(entity.Type == 0)
                {
                    //注册
                    //TODO:
                    ret = await AccountDBModel.Instance.Register(entity.UserName, entity.Pwd, entity.ChannelId, entity.deviceIdentifier, entity.deviceModel);
                }
                else
                {
                    //登录
                    ret = await AccountDBModel.Instance.Login(entity.UserName, entity.Pwd, entity.deviceIdentifier, entity.deviceModel);
                }
                int userId = ret.Data;
                AccountEntity accEntity = await AccountDBModel.Instance.GetEntity($"Id='{userId}'");
                await retEntity.SetRetAccountEntity(accEntity);
                returnValue.Data = retEntity;

                returnValue.HasError = ret.HasError;
                returnValue.ErrorMsg = ret.ErrorMsg;
            }
            catch (Exception ex) 
            {
                returnValue.HasError = true;
                returnValue.ErrorMsg = ex.Message;
            }

            return returnValue;
        }
    }

    /**
     * 客户端发过来的账号请求数据类
     */
    public class RequestAccountEntity
    {
        /// <summary>
        /// 类型 0:注册 1:登录
        /// </summary>
        public int Id { get; set; }
        public int Type { get; set; }
        public int ChannelId { get; set; }
        public string UserName { get; set; }
        public string Pwd { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public long t { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }
        /// <summary>
        /// 客户端标识符
        /// </summary>
        public string deviceIdentifier { get; set; }
        /// <summary>
        /// 客户设备型号
        /// </summary>
        public string? deviceModel { get; set; }

    }
}
