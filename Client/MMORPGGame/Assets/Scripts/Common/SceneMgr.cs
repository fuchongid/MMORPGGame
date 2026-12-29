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
    /// 选择角色场景
    /// </summary>
    public void LoadToSelectRole()
    {
        CurrentSceneType = SceneType.SelectRole;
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

    /// <summary>
    /// 去山谷地图
    /// </summary>
    public void LoadToShanGu()
    {
        CurrentSceneType = SceneType.ShanGu;
        SceneManager.LoadScene("Scene_Loading");
    }

}
