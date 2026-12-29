using LitJson;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Utils.FC;
using static System.Runtime.InteropServices.JavaScript.JSType;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAccount.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameServerController : ControllerBase
    {
        /// <summary>
        /// 区服添加操作
        /// </summary>
        /// <returns></returns>
        //GET: api/<GameServerController>
        //[HttpGet]
        //public async Task<IActionResult> Get()
        //{
        //    for (int i = 1; i <= 380; i++)
        //    {
        //        //向数据库插入区服数据
        //        await GameServerDBModel.Instance.InsertAsync(
        //            new GameServerEntity()
        //            {
        //                Status = 1,
        //                RunStatus = true,
        //                IsCommand = false,
        //                IsNew = false,
        //                Name = $"群雄争霸 {i}",
        //                Ip = "127.0.0.1",
        //                Port = 7200 + i,
        //                CreateTime = DateTime.Now,
        //                UpdateTime = DateTime.Now
        //            });
        //    }

        //    return Ok(new string[] { "插入成功" });
        //}



        //[HttpGet("{id}")]
        //public async Task<ReturnValue<List<RetGameServerPageEntity>>> GetPageEntity(int id)
        //{
        //    ReturnValue<List<RetGameServerPageEntity>> ret = new ReturnValue<List<RetGameServerPageEntity>>();

        //    List<RetGameServerPageEntity> pageEntity = await GameServerDBModel.Instance.GetGameServerPageList();
        //    if(pageEntity == null || pageEntity.Count == 0)
        //    {
        //        ret.HasError = true;
        //        ret.ErrorMsg = "没有查询到数据";
        //    }
        //    else
        //    {
        //        ret.HasError= false;
        //        ret.Data = pageEntity;
        //    }

        //    return ret;
        //}


        [HttpPost]
        public async Task<ReturnValue<object>> Post([FromBody] RequestGameServerEntity entity)
        {
            if (entity == null)
                return null;

            ReturnValue<object> ret = new ReturnValue<object>();

            //安全验证
            //1.判断时间戳：超过3秒，直接超时，返回错误
            long curTimeStamp = TimeUtil.GetTimestamp();
            //Console.WriteLine($"服务器当前时间戳:{curTimeStamp}");
            //Console.WriteLine($"客户端时间戳:{entity.t}");
            if (TimeUtil.GetTimestamp() - entity.t > 3)
            {
                ret.HasError = true;
                ret.ErrorMsg = "请求无效";
                return ret;
            }
            //2.验证签名
            string signServer = EncryptUtil.Md5(string.Format("{0}:{1}", entity.t, entity.deviceIdentifier));
            if (!signServer.Equals(entity.sign, StringComparison.CurrentCultureIgnoreCase))
            {
                ret.HasError = true;
                ret.ErrorMsg = "请求无效";
                return ret;
            }

            if (entity.type == 0)
            {
                //获取页签
                ret.Data = await GameServerDBModel.Instance.GetGameServerPageList();
            }
            else if (entity.type == 1)
            {
                //获取区服列表
                ret.Data = await GameServerDBModel.Instance.GetGameServerList(entity.pageIndex);
            }
            else if (entity.type == 2)
            {
                //更新最后登录信息
                AccountEntity accEntity = new()
                {
                    Id = (int)entity.UserId,
                    LastLoginServerId = entity.LastLoginServerId,
                    LastLoginServerName = entity.LastLoginServerName,
                    LastLoginServerTime = DateTime.Now
                };
                ret.Data = await AccountDBModel.Instance.UpdateFieldsAsync(accEntity, "LastLoginServerId", "LastLoginServerName", "LastLoginServerTime");
            }

            return ret;
        }


    }
}

public class RequestGameServerEntity
{
    public int type { get; set; }
    public int pageIndex { get; set; }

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


    /// <summary>
    /// 用户Id
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// 最近登录的服务器id
    /// </summary>
    public int? LastLoginServerId { get; set; }
    /// <summary>
    /// 最近登录的服务器名称
    /// </summary>
    public string? LastLoginServerName { get; set; }
    ///// <summary>
    ///// 最近登录的时间
    ///// </summary>
    //public DateTime? LastLoginServerTime { get; set; }
}
