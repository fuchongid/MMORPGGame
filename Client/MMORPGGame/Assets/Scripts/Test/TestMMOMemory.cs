using LitJson;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class TestMMOMemory : MonoBehaviour
{
    void Start()
    {
        //TestWebServerConnect();
        TestSocketServerConnect();
        //RunTestProto();
        //TestDelegateInit();
        ProtoEventInit();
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
    private void SendMsgKeyDown()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            //TestProto proto = new TestProto();
            //proto.Id = 1;
            //proto.Name = "测试协议";
            //proto.Type = 5;
            //proto.Price = 11111;
            //NetWorkSocket.Instance.SendMsg(proto.ToArray());

            //public string Name; //邮件名称
            //public ushort ErrorCode; //错误编码
            //public bool IsTest; //测试Bool
            //public float TestFloat; //测试Float
            //public double TestDouble; //测试Double
            //public long TestLong; //测试Long
            //public string TestString; //测试String

            RequestMailListProto proto = new RequestMailListProto();
            NetWorkSocket.Instance.SendMsg(proto.ToArray());
        }

    }
    #endregion

    #region 协议测试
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

    private void ProtoEventInit()
    {
        EventDispatcher.Instance.AddEventListener(ProtoCodeDef.GetMailList, OnGetMailList);
    }
    private void OnGetMailList(byte[] buffer)
    {
        GetMailListProto proto = GetMailListProto.GetProto(buffer);

        Debug.Log($"邮件数量:{proto.Count}");
    }

    #endregion

    #region 委托  观察者模式
    //委托原型(参数不固定)
    public delegate void OnActionHandler(params object[] param);

    //public event OnActionHandler e;

    //委托字典，将一类Action存放大一个List里面
    private Dictionary<ushort, List<OnActionHandler>> dic = new Dictionary<ushort, List<OnActionHandler>>();

    /// <summary>
    /// 添加监听
    /// </summary>
    /// <param name="actionID"></param>
    /// <param name="handler"></param>
    public void AddEventListener(ushort actionID, OnActionHandler handler)
    {
        if (dic.ContainsKey(actionID))
        {
            dic[actionID].Add(handler);
        }
        else
        {
            List<OnActionHandler> lst = new List<OnActionHandler>();
            lst.Add(handler);
            dic.Add(actionID, lst);
        }
    }

    /// <summary>
    /// 移除监听
    /// </summary>
    /// <param name="actionID"></param>
    /// <param name="handler"></param>
    public void RemoveEventListener(ushort actionID, OnActionHandler handler)
    {
        if (dic.ContainsKey(actionID))
        {
            dic[actionID].Remove(handler);
            if (dic[actionID].Count == 0)
            {
                dic.Remove(actionID);
            }
        }
    }

    /// <summary>
    /// 派发
    /// 派发的时候遍历所有添加了监听此actionID的Handler,然后执行
    /// 这些Handler在监听的时候存放到了list里面 dic[actionID].Add(handler)
    /// </summary>
    /// <param name="actionID"></param>
    /// <param name="param"></param>
    public void Dispatch(ushort actionID, params object[] param)
    {
        if (dic.ContainsKey(actionID))
        {
            List<OnActionHandler> lstHandler = dic[actionID];
            if (lstHandler != null && lstHandler.Count > 0)
            {
                for (int i = 0; i < lstHandler.Count; i++)
                {
                    if (lstHandler[i] != null)
                    {
                        lstHandler[i].Invoke(param);
                    }
                }
            }
        }


    }

    private void TestDelegateInit()
    {
        //添加监听
        AddEventListener(1, TestAction);
    }

    

    private void TestDelegateDestroy()
    {
        RemoveEventListener(1, TestAction);
    }

    private void TestAction(params object[] param)
    {
        Debug.Log($"{param.Length}");
        foreach (var obj in param)
        {
            Debug.Log(obj.ToString());
        }
    }

    private void TestDispatchKeyDown()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            //派发消息
            Dispatch(1, "boy", "gril");
        }
    }


    #endregion

    private void Update()
    {
        SendMsgKeyDown();
        TestDispatchKeyDown();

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
