using Microsoft.AspNetCore.Mvc;
using Utils.FC;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAccount.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeController : ControllerBase
    {
        // GET: api/<TimeController>
        [HttpGet]
        public ReturnValue<long> Get()
        {
            ReturnValue<long> ret = new ReturnValue<long>();
            ret.HasError = false;
            ret.Data = TimeUtil.GetTimestamp();
            return ret;
        }

    }
}
