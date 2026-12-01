using System.Collections;
using System.Collections.Generic;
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


    [HideInInspector]
    public static GlobalInit Instance;
    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

}
