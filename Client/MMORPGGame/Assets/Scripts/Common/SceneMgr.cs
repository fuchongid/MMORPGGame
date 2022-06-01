/*
 2 * ==============================================================================
 3 *
 4 * Filename: SceneMgr.cs
 5 * Description: 场景管理器
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-24 11:25:48
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 场景管理器
/// </summary>
public class SceneMgr : Singleton<SceneMgr>
{
    
    /// <summary>
    /// 当前场景类型
    /// </summary>
    /// <value></value>
    public SceneType CurrentSceneType
    {
        get;
        //无法在外部赋值
        private set;
    }

    /// <summary>
    /// 去登录场景
    /// </summary>
    public void LoadToLogin()
    {
        CurrentSceneType = SceneType.Login;
        SceneManager.LoadScene("Scene_Loading");

    }

    /// <summary>
    /// 去主城
    /// </summary>
    public void LoadToCity()
    {
        CurrentSceneType = SceneType.City;
        SceneManager.LoadScene("Scene_Loading");
        
    }

}
