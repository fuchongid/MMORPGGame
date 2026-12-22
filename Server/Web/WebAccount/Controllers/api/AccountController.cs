using LitJson;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Utils.FC;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAccount.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        //[FromBody] 就是“从请求体读 JSON，反序列化成这个实体”
        [HttpPost]
        public IActionResult Post([FromBody] RequestAccountEntity entity)
        {
            if (entity == null)
                return BadRequest();

            ReturnValue<int> ret = new ReturnValue<int>();

            //安全验证
            //1.判断时间戳：超过3秒，直接超时，返回错误
            if (TimeUtil.GetTimestamp() - entity.t > 3)
            {
                ret.HasError = true;
                ret.ErrorMsg = "请求无效";
                return Ok(ret);
            }
            //2.验证签名
            string signServer = EncryptUtil.Md5(string.Format("{0}:{1}", entity.t, entity.cdId));
            if(!signServer.Equals(entity.sign, StringComparison.CurrentCultureIgnoreCase))
            {
                ret.HasError = true;
                ret.ErrorMsg = "请求无效";
                return Ok(ret);
            }

            try
            {
                if(entity.Type == 0)
                {
                    //注册
                    //TODO:
                    ret = AccountDBModel.Instance.Register(entity.UserName, entity.Pwd, entity.ChannelId).GetAwaiter().GetResult();
                }
                else
                {
                    //登录
                    ret = AccountDBModel.Instance.Login(entity.UserName, entity.Pwd).GetAwaiter().GetResult();

                }
            }
            catch (Exception ex) 
            {
                ret.HasError = true;
                ret.ErrorMsg = ex.Message;
            }

            //Ok是系统封装的返回类，也可以自己封装一个，返回类型修改成自己的
            return Ok(ret);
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
        public string? UserName { get; set; }
        public string? Pwd { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public long t { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        public string? sign { get; set; }
        /// <summary>
        /// 客户端设备Id
        /// </summary>
        public string? cdId { get; set; }

    }
}
