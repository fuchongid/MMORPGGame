/*
 2 * ==============================================================================
 3 *
 4 * Filename: GlobalInit.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-29 17:50:37
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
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

    
    #endregion
    [HideInInspector]
    public GlobalInit Instance;
    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

}
