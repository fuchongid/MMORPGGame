using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

/// <summary>
/// 类简介
/// </summary>
public class GlobalInit : MonoBehaviour
{
    #region 常量
    /// <summary>
    /// 用户名key
    /// </summary>
    public const string MMO_USERNAME = "MMO_USERNAME";
    /// <summary>
    /// 密码key
    /// </summary>
    public const string MMO_PASSWORD = "MMO_PASSWORD";
    /// <summary>
    /// 账号服务器地址
    /// </summary>
    public const string WebAccountUrl = "https://localhost:7203/";
    /// <summary>
    /// 游戏服务器ip地址
    /// </summary>
    public const string ServerIp = "127.0.0.1";
    /// <summary>
    /// 游戏服务器端口号
    /// </summary>
    public const int ServerPort = 1011;


    #endregion

    /// <summary>
    /// 玩家注册时的昵称
    /// </summary>
    //[HideInInspector]
    public string CurRoleNickName;

    /// <summary>
    /// 当前玩家
    /// </summary>
    [HideInInspector]
    public RoleCtrl CurPlayer;

    /// <summary>
    /// 游戏开始时的服务器时间戳
    /// </summary>
    [HideInInspector]
    public long GameStartServerTime;

    /// <summary>
    /// 当前服务器时间
    /// </summary>
    [HideInInspector]
    public long CurrServerTime
    {
        get
        {
            //Time.realtimeSinceStartup : 游戏启动后经过了多长时间
            return GameStartServerTime + Convert.ToInt64(Time.realtimeSinceStartup);
        }
    }

    private string m_ClientDeviceID;
    /// <summary>
    /// 客户端设备ID
    /// </summary>
    public string ClientDeviceID
    {
        get
        {
            if(string.IsNullOrEmpty(m_ClientDeviceID))
            {
                //windows平台获取方法
                NetworkInterface[] faces = NetworkInterface.GetAllNetworkInterfaces();
                if(faces != null && faces.Length > 0)
                {
                    m_ClientDeviceID = faces[0].GetPhysicalAddress().ToString();
                }

            }
            return m_ClientDeviceID;
        }

    }

    [HideInInspector]
    public static GlobalInit Instance;
    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        //获取服务器时间
        NetWorkHttp.Instance.SendData($"{WebAccountUrl}api/time", GetTimeCallBack);
    }
    
    private void GetTimeCallBack(CallBackArgs args)
    {
        if(!args.HasError)
        {
            GameStartServerTime = Convert.ToInt64(args.Data);
            Debug.Log($"ServerTimestamp = {GameStartServerTime}");
        }
    }
}
