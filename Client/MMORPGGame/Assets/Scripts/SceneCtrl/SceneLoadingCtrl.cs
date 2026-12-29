using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loading场景控制器
/// </summary>
public class SceneLoadingCtrl : MonoBehaviour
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
        DelegateDefine.Instance.OnSceneLoadOK += OnSceneLoadOK;
        LayerUIMgr.Instance.Reset();
        StartCoroutine(LoadingScene());
        // m_UILoadingCtrl.SetProgressValue(0);
    }

    void OnDestroy()
    {
        DelegateDefine.Instance.OnSceneLoadOK -= OnSceneLoadOK;
    }
    //场景加载完毕
    private void OnSceneLoadOK()
    {
        if(m_UILoadingCtrl != null)
        {
            Destroy(m_UILoadingCtrl.gameObject);
            m_UILoadingCtrl = null;
        }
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
            case SceneType.SelectRole:
                strSceneName = "Scene_SelectRole";
                break;
            case SceneType.City:
                strSceneName = "Scene_Main_City";
                break;
            case SceneType.ShanGu:
                strSceneName = "GameScene_ShanGu";
                break;
        }

        //异步加载
        m_Async = SceneManager.LoadSceneAsync(strSceneName, LoadSceneMode.Additive);
        //allowSceneActivation没设置成true之前是不会加载完毕的
        m_Async.allowSceneActivation = false;
        yield return m_Async;

    }

    
    void Update()
    {
        if (m_Async == null)
            return;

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


        m_UILoadingCtrl?.SetProgressValue(m_CurrProgress);
        
    }
}
