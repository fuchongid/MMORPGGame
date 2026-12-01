using LitJson;
using System;
using System.Text.RegularExpressions;
using UnityEngine;

public class TestMMOMemory : MonoBehaviour
{
    void Start()
    {
        //TestWebServerConnect();
        TestSocketServerConnect();
        RunTestProto();


    }

    #region Http WebServer 链接测试
    private void TestWebServerConnect()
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
            if (!ret.HasError)
            {
                Debug.Log("用户编号 = " + ret.RetData);
            }

        }
    }
    #endregion

    #region Socket 服务器连接测试
    private void TestSocketServerConnect()
    {
        //链接到服务器
        NetWorkSocket.Instance.Connect(GlobalInit.ServerIp, GlobalInit.ServerPort);
    }

    #endregion

    #region Socket 发送消息测试
    //发消息
    private void SendMsg(string msg)
    {
        using (MMOMemoryStream ms = new MMOMemoryStream())
        {
            ms.WriteUTF8String(msg);
            NetWorkSocket.Instance.SendMsg(ms.ToArray());
        }
    }

    private void SendMsgKeyDown()
    {
        if (Input.GetKeyDown(KeyCode.A))

        {
            SendMsg("你好啊A!");
        }
        else if (Input.GetKeyDown(KeyCode.B))
        {
            SendMsg("你好啊B!");
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            for (int i = 0; i < 10; i++)
            {
                SendMsg("你好循环" + i);
            }
        }
    }
    #endregion

    private void RunTestProto()
    {
        TestProto proto = new TestProto();
        proto.Id = 1;
        proto.Name = "测试协议";
        proto.Type = 1;
        proto.Price = 100d;

        // 1.json方式
        string jsonStr = JsonMapper.ToJson(proto);
        //将 \uXXXX 还原为中文
        //封装的是这段代码
        //jsonStr = Regex.Replace(jsonStr, @"\\u([0-9a-fA-F]{4})",
        //                      match => ((char)Convert.ToInt32(match.Groups[1].Value, 16)).ToString());
        jsonStr = Regex.Unescape(jsonStr);
        byte[] buffer;
        using (MMOMemoryStream ms = new MMOMemoryStream())
        {
            ms.WriteUTF8String(jsonStr);
            buffer = ms.ToArray();
        }
        //json转换成byte[]数组，长度是55
        Debug.Log(buffer.Length);


        buffer = proto.ToArray();
        //单独转换，(长度是30,所以，单独转换每个属性数据，更加节约内存容量)
        Debug.Log(buffer.Length);

        //将转byte[]数组再次转换回协议对象
        TestProto changeProto = TestProto.GetProto(buffer);
        Debug.Log(changeProto.Name);
    }



    private void Update()
    {
        //SendMsgKeyDown();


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
