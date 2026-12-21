using LitJson;
using Microsoft.AspNetCore.Mvc;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAccount.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        // GET: api/<AccountController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<AccountController>/5
        [HttpGet("{id}")]
        public AccountEntity Get(int id)
        {
            //TODO:
            //return AccountDBModel.Instance.GetByIdAsync(id);
            return null;
        }

        //POST api/<AccountController>
        //[HttpPost]
        //public void Post([FromBody] string postData)
        //{
        //    Console.WriteLine(postData);
        //}

        //[FromBody] 就是“从请求体读 JSON，反序列化成这个实体”
        [HttpPost]
        public IActionResult Post([FromBody] RequestAccountEntity entity)
        {
            if (entity == null)
                return BadRequest();

            ReturnValue<int> ret = new ReturnValue<int>();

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

        // PUT api/<AccountController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<AccountController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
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
    }
}
