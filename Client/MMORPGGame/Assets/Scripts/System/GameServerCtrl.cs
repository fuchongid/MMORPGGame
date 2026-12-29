using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;
using static UnityEngine.Application;
using static UnityEngine.EventSystems.EventTrigger;

public class GameServerCtrl : SystemCtrlBase<GameServerCtrl>, ISystemCtrl
{
    #region 属性
    /// <summary>
    /// 选择服务器视图
    /// </summary>
    private UIGameServerSelectView m_serverSelectView;


    /// <summary>
    /// 进入游戏视图
    /// </summary>
    private UIGameServerEnterView m_serverEnterView;
    #endregion

    /// <summary>
    /// 页面数据缓存
    /// </summary>
    Dictionary<int, List<RetGameServerEntity>> m_GameServerDic = new Dictionary<int, List<RetGameServerEntity>>();
    /// <summary>
    /// 当前选择的页
    /// </summary>
    private int m_CurrSelectPageIdx;
    private bool m_IsBusy = false;

    /// <summary>
    /// 构造函数
    /// </summary>
    public GameServerCtrl()
    {
        //添加按钮点击监听
        AddEventListener(ConstDefine.UIGameServerEnterView_BtnSelectGameServer, UIGameServerEnterViewBtnSelectGameServerClick);
        AddEventListener(ConstDefine.UIGameServerEnterView_BtnEnterGameServer, UIGameServerEnterViewBtnEnterGameServerClick);

        //服务器链接成功委托回调
        NetWorkSocket.Instance.OnConnectOK = OnConnectOKCallBack;
    }

    public override void Dispose()
    {
        RemoveEventListener(ConstDefine.UIGameServerEnterView_BtnSelectGameServer, UIGameServerEnterViewBtnSelectGameServerClick);
        RemoveEventListener(ConstDefine.UIGameServerEnterView_BtnEnterGameServer, UIGameServerEnterViewBtnEnterGameServerClick);

    }

    /// <summary>
    /// 选择区服
    /// </summary>
    /// <param name="p"></param>
    private void UIGameServerEnterViewBtnSelectGameServerClick(object[] p)
    {
        //先打开视图
        m_serverSelectView = UIViewUtil.Instance.OpenWindow(WindowUIType.GameServerSelect, () =>
        {
            GetGameServerPage();
            m_serverSelectView.SetSelectGameServerUI(GlobalInit.Instance.CurrSelectGameServer);
        }).GetComponent<UIGameServerSelectView>();
        m_serverSelectView.OnGameServerPageClick = OnGameServerPageClick;
        m_serverSelectView.OnGameServerClick = OnGameServerClick;
        
    }

    private void OnGameServerClick(RetGameServerEntity entity)
    {
        GlobalInit.Instance.CurrSelectGameServer = entity;
        
        m_serverSelectView.Close();
        if (m_serverEnterView != null)
        {
            m_serverEnterView.SetUI(entity);
        }

    }

    private void OnGameServerPageClick(int pageIndex)
    {
        GetGameServer(pageIndex);
    }

  

    /// <summary>
    /// 获取页签
    /// </summary>
    private void GetGameServerPage()
    {
        Dictionary<string, object> accountDic = new Dictionary<string, object>();
        accountDic["type"] = 0;
        string url = $"{GlobalInit.WebAccountUrl}api/gameserver";
        NetWorkHttp.Instance.SendData(url, OnGetGameServerPageCallBack, isPost: true, dic: accountDic);
    }

    /// <summary>
    /// 获取区服
    /// </summary>
    /// <param name="pageIndex"></param>
    private void GetGameServer(int pageIndex)
    {
        if (m_IsBusy) return;
        m_CurrSelectPageIdx = pageIndex;
        m_IsBusy = true;

        //缓存读取
        if(m_GameServerDic.ContainsKey(pageIndex))
        {
            if (m_serverSelectView != null)
            {
                m_serverSelectView.SetGameServerUI(m_GameServerDic[pageIndex]);
            }
            m_IsBusy = false;
            return;
        }

        Dictionary<string, object> accountDic = new Dictionary<string, object>();
        accountDic["type"] = 1;
        accountDic["pageIndex"] = pageIndex;
        string url = $"{GlobalInit.WebAccountUrl}api/gameserver";
        NetWorkHttp.Instance.SendData(url, OnGetGameServerCallBack, isPost: true, dic: accountDic);
    }

    /// <summary>
    /// 更新最后登录的服务器
    /// </summary>
    private void UpdateLastLoginServer(RetAccountEntity accEntity, RetGameServerEntity gsEntity)
    {
        Dictionary<string, object> accountDic = new Dictionary<string, object>();
        accountDic["type"] = 2;
        accountDic["UserId"] = accEntity.Id;
        accountDic["LastLoginServerId"] = gsEntity.Id;
        accountDic["LastLoginServerName"] = gsEntity.Name;
        string url = $"{GlobalInit.WebAccountUrl}api/gameserver";
        NetWorkHttp.Instance.SendData(url, OnUpdateLastLoginServerCallBack, isPost: true, dic: accountDic);
    }
    
    //更新会后登录服务器回调
    private void OnUpdateLastLoginServerCallBack(ReturnValue obj)
    {
        if(obj.HasError)
        {
            Debug.LogError(obj.ErrorMsg);
        }
        else
        {
            Debug.Log("更新最后登录服务器完毕");
        }
    }

    /// <summary>
    /// 获取区服页签
    /// </summary>
    /// <param name="value"></param>
    private void OnGetGameServerPageCallBack(ReturnValue value)
    {
        if(value.HasError)
        {
            Debug.LogError(value.ErrorMsg);
            return;
        }

        List<RetGameServerPageEntity> lst = JsonMapper.ToObject<List<RetGameServerPageEntity>>(value.Data.ToJson());
        if (lst == null)
        {
            return;
        }

        //AppDebug.Log("页签数量 = " + lst.Count);
        //for (int i = 0; i < lst.Count; i++)
        //{
        //    AppDebug.Log("页签名称 : " + lst[i].PageName);
        //}

        if (m_serverSelectView != null)
        {
            lst.Insert(0, new RetGameServerPageEntity() { PageIndex = 0, PageName = "推荐服" });
            m_serverSelectView.SetGameServerPageUI(lst);
        }

        //防止服务器并发问题，获取页签返回之后再获取服务器列表
        GetGameServer(0);
    }

    /// <summary>
    /// 获取区服数据
    /// </summary>
    /// <param name="value"></param>
    private void OnGetGameServerCallBack(ReturnValue value)
    {
        m_IsBusy = false;
        if (value.HasError)
        {
            Debug.LogError(value.ErrorMsg);
            return;
        }

        List<RetGameServerEntity> lst = JsonMapper.ToObject<List<RetGameServerEntity>>(value.Data.ToJson());

        //缓存页面数据
        m_GameServerDic[m_CurrSelectPageIdx] = lst;

        //AppDebug.Log("服务器数量 = " + lst.Count);
        //for(int i = 0; i < lst.Count; i++)
        //{
        //    AppDebug.Log("服务器名称 :" + lst[i].Name);
        //    AppDebug.Log("IP :" + lst[i].Ip);
        //}

        if (m_serverSelectView != null)
        {
            m_serverSelectView.SetGameServerUI(lst);
        }
    }



    /// <summary>
    /// 进入游戏
    /// </summary>
    /// <param name="p"></param>
    private void UIGameServerEnterViewBtnEnterGameServerClick(object[] p)
    {
        //连接游戏服
        NetWorkSocket.Instance.Connect(GlobalInit.Instance.CurrSelectGameServer.Ip, GlobalInit.Instance.CurrSelectGameServer.Port);
    }

    /// <summary>
    /// 链接成功回调
    /// </summary>
    private void OnConnectOKCallBack()
    {
        Log("和服务器连接成功");
        //更新本地登录信息
        UpdateLastLoginServer(GlobalInit.Instance.CurrAccount, GlobalInit.Instance.CurrSelectGameServer);

        //加载选角场景
        SceneMgr.Instance.LoadToSelectRole();
    }

    public void OpenView(WindowUIType uiType)
    {
        switch(uiType)
        {
            case WindowUIType.GameServerEnter:
                OpenGameServerEnterView();
                break;
            case WindowUIType.GameServerSelect:
                OpenGameServerSelectView();
                break;
        }

    }

    private void OpenGameServerEnterView()
    {
        m_serverEnterView= UIViewUtil.Instance.OpenWindow(WindowUIType.GameServerEnter, () =>
        {
            m_serverEnterView.SetUI(GlobalInit.Instance.CurrSelectGameServer);
        }).GetComponent<UIGameServerEnterView>();
    }

    private void OpenGameServerSelectView()
    {
        m_serverSelectView = UIViewUtil.Instance.OpenWindow(WindowUIType.GameServerSelect).GetComponent<UIGameServerSelectView>();

        m_serverSelectView.SetSelectGameServerUI(GlobalInit.Instance.CurrSelectGameServer);
    }
}
