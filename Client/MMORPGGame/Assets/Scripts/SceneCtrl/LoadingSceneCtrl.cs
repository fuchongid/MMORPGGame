/*
 2 * ==============================================================================
 3 *
 4 * Filename: LoadingSceneCtrl.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-30 10:44:35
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
/// Loading场景控制器
/// </summary>
public class LoadingSceneCtrl : MonoBehaviour
{
    /// <summary>
    /// Loading UI场景控制器
    /// (通用loading界面,每次切换场景的时候都会先显示这个loading界面)
    /// </summary>
    [SerializeField]
    private UISceneLoadingCtrl m_UILoadingCtrl;

    private AsyncOperation m_Async = null;

    /// <summary>
    /// 当前进度
    /// </summary>
    private int m_CurrProgress = 0;
    void Start()
    {
        LayerUIMgr.Instance.Reset();
        StartCoroutine(LoadingScene());
        // m_UILoadingCtrl.SetProgressValue(0);
    }

    /// <summary>
    /// 加载loading场景(协程异步加载)
    /// </summary>
    /// <returns></returns>
    private IEnumerator LoadingScene()
    {
        string strSceneName = string.Empty;
        switch(SceneMgr.Instance.CurrentSceneType)
        {
            case SceneType.Login:
                strSceneName = "Scene_Login";
                break;
            case SceneType.City:
                strSceneName = "GameScene_ShanGu";
                break;
        }

        //异步加载
        m_Async = SceneManager.LoadSceneAsync(strSceneName);
        //allowSceneActivation没设置成true之前是不会加载完毕的
        m_Async.allowSceneActivation = false;
        yield return m_Async;

    }

    
    void Update()
    {
        int toProgress = 0;
        if(m_Async.progress < 0.9f)
        {
            toProgress = (int)m_Async.progress * 100;
        }
        else
        {
            toProgress = 100;
        }

        if(toProgress == 0)
        {
            //还未开始加载
            return;
        }
        
        if(m_CurrProgress < toProgress)
        {
            //让进度条尽量匀速增长,不至于看起来卡顿
            m_CurrProgress++;
        }
        else
        {
            m_Async.allowSceneActivation = true;
        }

        // Debug.Log("m_CurrProgress : " + m_CurrProgress);
        // Debug.Log("toProgress : " + toProgress);


        m_UILoadingCtrl.SetProgressValue(m_CurrProgress);
        
    }
}
