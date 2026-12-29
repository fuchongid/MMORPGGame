using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.iOS;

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

    /// <summary>
    /// 当前账号
    /// </summary>
    [HideInInspector]
    public RetAccountEntity CurrAccount;

    /// <summary>
    /// 当前选择的区服
    /// </summary>
    [HideInInspector]
    public RetGameServerEntity CurrSelectGameServer;

    [HideInInspector]
    public static GlobalInit Instance;
    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);

        //语言设置
        //LanguageDBModel.Instance.CurrLanguage = Language.CN;
    }

    void Start()
    {
        //获取服务器时间
        NetWorkHttp.Instance.SendData($"{WebAccountUrl}api/time", GetTimeCallBack);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.D) && Input.GetKeyDown(KeyCode.F))
        {
            //清空本地缓存
            PlayerPrefs.DeleteAll();
            Debug.Log("已经清除本地存储");
        }
    }
    
    private void GetTimeCallBack(ReturnValue args)
    {
        if(!args.HasError)
        {
            GameStartServerTime = Convert.ToInt64(args.Data.ToString());
            Debug.Log($"ServerTimestamp = {GameStartServerTime}");
        }
    }
}
