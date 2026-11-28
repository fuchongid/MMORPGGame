using LitJson;
using System;
using UnityEngine;

public class TestMMOMemory : MonoBehaviour
{
    void Start()
    {
        string url = $"{GlobalInit.WebAccountUrl}api/account";
        //if (!NetWorkHttp.Instance.IsBusy)
        //{
        //    NetWorkHttp.Instance.SendData($"{url}/1", GetCallback);
        //}

        if (!NetWorkHttp.Instance.IsBusy)
        {
            var account = new RequestAccountEntity
            {
                Type = 0,
                UserName = "ttt",
                Pwd = "123",
            };
            string accountJson = JsonMapper.ToJson(account);
            NetWorkHttp.Instance.SendData($"{url}", PostCallback, true, accountJson);

            // 服务端是 [FromBody] string value 时，body 必须是一个 JSON 字符串字面量，
            // 即最外层要带一对双引号。C# 里用 \" 表示引号：
            //   "\"requestBody\""  → 发出去的 body 是: "requestBody"  → 服务端 value = requestBody  ✅
            //   "requestBody"      → 发出去的 body 是: requestBody    → 非法 JSON，服务端 400  ❌
            //NetWorkHttp.Instance.SendData($"{url}", PostCallback, true, "\"requestBody\"");

        }
    }

    private void GetCallback(CallBackArgs obj)
    {
        if (obj.HasError)
        {
            Debug.Log(obj.ErrorMsg);
        }
        else
        {
            //使用LitJson库，解析json
            AccountEntity entity = JsonMapper.ToObject<AccountEntity>(obj.Json);
            Debug.Log(entity.UserName);
        }
    }

    private void PostCallback(CallBackArgs obj)
    {
        if (obj.HasError)
        {
            Debug.Log(obj.ErrorMsg);
        }
        else
        {
            //使用LitJson库，解析json
            ReturnValue ret = JsonMapper.ToObject<ReturnValue>(obj.Json);
            if(!ret.HasError)
            {
                Debug.Log("用户编号 = " + ret.RetData);
            }

        }
    }
}

public class RequestAccountEntity
{
    /// <summary>
    /// 类型
    /// </summary>
    public int Type { get; set; }
    public string? UserName { get; set; }
    public string? Pwd { get; set; }
}
