using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

/// <summary>
/// 账户系统控制器
/// 控制注册登录的界面开启和关闭
/// </summary>
public class AccountCtrl : SystemCtrlBase<AccountCtrl>, ISystemCtrl 
{
    #region 属性
    /// <summary>
    /// 登录窗口
    /// </summary>
    private UILoginView m_LoginView;

    //注册窗口
    private UIRegView m_RegView;

    //是否自动登录
    private bool m_IsAutoLogin;
    #endregion

    /// <summary>
    /// 构造函数
    /// </summary>
    public AccountCtrl() 
    {
        //添加按钮点击监听
        AddEventListener(ConstDefine.UILoginView_BtnLogin, LoginViewBtnLoginClick);
        AddEventListener(ConstDefine.UILoginView_BtnToReg, LoginViewBtnToRegClick);
        AddEventListener(ConstDefine.UIRegView_BtnReg, RegViewBtnRegClick);
        AddEventListener(ConstDefine.UIRegView_BtnToLogin, RegViewBtnToLoginClick);
    }

    /// <summary>
    /// 快速登录
    /// </summary>
    public void QuickLogin()
    {
        //1.判断本地账号
        //2.如果本地没有账号 进入注册view
        //3.如果本地有账号，则自动登录  登录成功后 返回进入游戏的View
        if(!PlayerPrefs.HasKey(ConstDefine.Login_AccountID))
        {
            OpenRegView();
        }
        else
        {
            //自动登录
            m_IsAutoLogin = true;
            Dictionary<string, object> accountDic = new Dictionary<string, object>();
            accountDic["Type"] = AccountCtrlType.Login;
            accountDic["UserName"] = PlayerPrefs.GetString(ConstDefine.Login_AccountUserName);
            accountDic["Pwd"] = PlayerPrefs.GetString(ConstDefine.Login_AccountPwd);
            accountDic["ChannelId"] = 1;

            string url = $"{GlobalInit.WebAccountUrl}api/account";
            NetWorkHttp.Instance.SendData(url, LoginCallBack, isPost: true, dic: accountDic);

        }
    }

    #region 打开窗口
    public void OpenView(WindowUIType uiType)
    {
        switch(uiType)
        {
            case WindowUIType.Login:
                OpenLoginView();
                break;
            case WindowUIType.Reg:
                OpenRegView();
                break;
            default:
                break;
        }
    }

    #endregion

    /// <summary>
    /// 注册视图，去登录按钮点击
    /// </summary>
    /// <param name="param"></param>
    private void RegViewBtnToLoginClick(object[] param)
    {
        Log("去登录按钮点击");
        m_RegView.CloseAndOpenNext(WindowUIType.Login);
    }

    /// <summary>
    /// 注册视图，注册按钮
    /// </summary>
    /// <param name="param"></param>
    private void RegViewBtnRegClick(object[] param)
    {
        if(string.IsNullOrEmpty(m_RegView.txtUserName.text))
        {
            this.ShowMessage("注册提示", "请输入用户名", MessageViewType.Ok);
            return;
        }
        else if (string.IsNullOrEmpty(m_RegView.txtPwd.text))
        {
            //Log("请输入密码");
            this.ShowMessage("注册提示", "请输入密码", MessageViewType.Ok);
            return;
        }

        Dictionary<string, object> accountDic = new Dictionary<string, object>();
        accountDic["Type"] = AccountCtrlType.Reg;
        accountDic["UserName"] = m_RegView.txtUserName.text;
        accountDic["Pwd"] = m_RegView.txtPwd.text;
        accountDic["ChannelId"] = 1;

        string url = $"{GlobalInit.WebAccountUrl}api/account";
        NetWorkHttp.Instance.SendData(url, RegCallBack, isPost:true, dic: accountDic);

    }

    private void RegCallBack(ReturnValue args)
    {
        if(args.HasError)
        {
            //LogError("注册失败:" + args.ErrorMsg);
            this.ShowMessage("注册失败", "args.ErrorMsg", MessageViewType.Ok);
        }
        else
        {
            //Log("注册成功 Id = " + args.Data);
            //this.ShowMessage("注册成功", "注册成功", MessageViewType.Ok);

            RetAccountEntity accEntity = JsonMapper.ToObject<RetAccountEntity>(args.Data.ToJson());
            Log("注册成功: Id = " + accEntity.Id);
            SetCurrSelectGameServer(accEntity);

            Statistics.Reg(Convert.ToInt32(accEntity.Id), m_RegView.txtUserName.text);

            //本地存储数据
            PlayerPrefs.SetInt(ConstDefine.Login_AccountID, accEntity.Id);
            PlayerPrefs.SetString(ConstDefine.Login_AccountUserName, m_RegView.txtUserName.text);
            PlayerPrefs.SetString(ConstDefine.Login_AccountPwd, m_RegView.txtPwd.text);

            m_RegView.CloseAndOpenNext(WindowUIType.GameServerEnter);
        }
    }

    /// <summary>
    /// 登录视图，去注册按钮点击
    /// </summary>
    /// <param name="param"></param>
    private void LoginViewBtnToRegClick(object[] param)
    {
        Log("去注册按钮点击");
        m_LoginView.CloseAndOpenNext(WindowUIType.Reg);
    }

    /// <summary>
    /// 登录视图，登录按钮
    /// </summary>
    /// <param name="param"></param>
    private void LoginViewBtnLoginClick(object[] param)
    {
        //Log("账号登录按钮点击");
        if (string.IsNullOrEmpty(m_LoginView.txtUserName.text))
        {
            //Log("请输入用户名");
            this.ShowMessage("登录提示", "请输入用户名", MessageViewType.Ok);
            return;
        }

        if (string.IsNullOrEmpty(m_LoginView.txtPwd.text))
        {
            //Log("请输入密码");
            this.ShowMessage("登录提示", "请输入密码", MessageViewType.Ok);
            return;
        }

        m_IsAutoLogin = false;

        Dictionary<string, object> accountDic = new Dictionary<string, object>();
        accountDic["Type"] = AccountCtrlType.Login;
        accountDic["UserName"] = m_LoginView.txtUserName.text;
        accountDic["Pwd"] = m_LoginView.txtPwd.text;
        accountDic["ChannelId"] = 1;

        string url = $"{GlobalInit.WebAccountUrl}api/account";
        NetWorkHttp.Instance.SendData(url, LoginCallBack, isPost: true, dic: accountDic);

    }

    private void SetCurrSelectGameServer(RetAccountEntity accEntity)
    {
        RetGameServerEntity currGameServerEntity = new RetGameServerEntity();
        currGameServerEntity.Id = (int)accEntity.LastServerId;
        currGameServerEntity.Name = accEntity.LastServerName;
        currGameServerEntity.Ip = accEntity.LastServerIP;
        currGameServerEntity.Port = (int)accEntity.LastServerPort;

        GlobalInit.Instance.CurrAccount = accEntity;
        GlobalInit.Instance.CurrSelectGameServer = currGameServerEntity;
    }

    private void LoginCallBack(ReturnValue args)
    {
        if (args.HasError)
        {
            LogError("登录失败:" + args.ErrorMsg);
            this.ShowMessage("登录失败", args.ErrorMsg, MessageViewType.Ok);
        }
        else
        {
            var json = args.Data.ToJson();
            RetAccountEntity accEntity = JsonMapper.ToObject<RetAccountEntity>(args.Data.ToJson());
            Log("登录成功: Id = " + accEntity.Id);

            SetCurrSelectGameServer(accEntity);

            string userName;
            if (m_IsAutoLogin)
            {
                userName = PlayerPrefs.GetString(ConstDefine.Login_AccountUserName);
                UIViewMgr.Instance.OpenWindow(WindowUIType.GameServerEnter);
            }
            else
            {
                userName = m_LoginView.txtUserName.text;
                //本地存储数据
                PlayerPrefs.SetInt(ConstDefine.Login_AccountID, accEntity.Id);
                PlayerPrefs.SetString(ConstDefine.Login_AccountUserName, m_LoginView.txtUserName.text);
                PlayerPrefs.SetString(ConstDefine.Login_AccountPwd, m_LoginView.txtPwd.text);
                m_LoginView.CloseAndOpenNext(WindowUIType.GameServerEnter);

            }
            Statistics.Login(accEntity.Id, userName);

            
        }
    }

    public void OpenLoginView()
    {
        m_LoginView = UIViewUtil.Instance.OpenWindow(WindowUIType.Login).GetComponent<UILoginView>();
    }

    public void OpenRegView()
    {
        m_RegView = UIViewUtil.Instance.OpenWindow(WindowUIType.Reg).GetComponent<UIRegView>();
    }



    public override void Dispose()
    {
        RemoveEventListener(ConstDefine.UILoginView_BtnLogin, LoginViewBtnLoginClick);
        RemoveEventListener(ConstDefine.UILoginView_BtnToReg, LoginViewBtnToRegClick);
        RemoveEventListener(ConstDefine.UIRegView_BtnReg, RegViewBtnRegClick);
        RemoveEventListener(ConstDefine.UIRegView_BtnToLogin, RegViewBtnToLoginClick);
        base.Dispose();
    }
    
}
