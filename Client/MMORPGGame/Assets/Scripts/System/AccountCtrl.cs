using LitJson;
using System;
using System.Collections;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

/// <summary>
/// 账户系统控制器
/// 控制注册登录的界面开启和关闭
/// </summary>
public class AccountCtrl : Singleton<AccountCtrl>, ISystemCtrl 
{
    #region 属性
    /// <summary>
    /// 登录窗口
    /// </summary>
    private UILoginView loginView;

    //注册窗口
    private UIRegView regView;
    #endregion

    /// <summary>
    /// 构造函数
    /// </summary>
    public AccountCtrl() 
    {
        //添加按钮点击监听
        UIDispatcher.Instance.AddEventListener(ConstDefine.UILoginView_BtnLogin, LoginViewBtnLoginClick);
        UIDispatcher.Instance.AddEventListener(ConstDefine.UILoginView_BtnToReg, LoginViewBtnToRegClick);
        UIDispatcher.Instance.AddEventListener(ConstDefine.UIRegView_BtnReg, RegViewBtnRegClick);
        UIDispatcher.Instance.AddEventListener(ConstDefine.UIRegView_BtnToLogin, RegViewBtnToLoginClick);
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
        Debug.Log("去登录按钮点击");
        regView.Close();
        regView.OnViewClose = OpenLoginView;
    }

    /// <summary>
    /// 注册视图，注册按钮
    /// </summary>
    /// <param name="param"></param>
    private void RegViewBtnRegClick(object[] param)
    {
        if(string.IsNullOrEmpty(regView.txtUserName.text))
        {
            Debug.Log("请输入用户名");
            return;
        }

        if (string.IsNullOrEmpty(regView.txtPwd.text))
        {
            Debug.Log("请输入密码");
            return;
        }

        RequestAccountEntity regAccountEntity = new RequestAccountEntity();
        regAccountEntity.Type = 0;
        regAccountEntity.UserName = regView.txtUserName.text;
        regAccountEntity.Pwd = regView.txtPwd.text;
        regAccountEntity.ChannelId = 1;

        string accountJson = JsonMapper.ToJson(regAccountEntity);

        string url = $"{GlobalInit.WebAccountUrl}api/account";
        NetWorkHttp.Instance.SendData(url, RegCallBack, isPost:true, json:accountJson);

    }

    private void RegCallBack(CallBackArgs args)
    {
        if(args.HasError)
        {
            Debug.Log("注册失败:" + args.ErrorMsg);
        }
        else
        {
            Debug.Log("注册成功 Id = " + args.RetData);
        }
    }

    /// <summary>
    /// 登录视图，去注册按钮点击
    /// </summary>
    /// <param name="param"></param>
    private void LoginViewBtnToRegClick(object[] param)
    {
        Debug.Log("去注册按钮点击");
        loginView.Close();
        loginView.OnViewClose = OpenRegView;
    }

    /// <summary>
    /// 登录视图，登录按钮
    /// </summary>
    /// <param name="param"></param>
    private void LoginViewBtnLoginClick(object[] param)
    {
        Debug.Log("账号登录按钮点击");

        if (string.IsNullOrEmpty(loginView.txtUserName.text))
        {
            Debug.Log("请输入用户名");
            return;
        }

        if (string.IsNullOrEmpty(loginView.txtPwd.text))
        {
            Debug.Log("请输入密码");
            return;
        }

        RequestAccountEntity regAccountEntity = new RequestAccountEntity();
        regAccountEntity.Type = 1;
        regAccountEntity.UserName = loginView.txtUserName.text;
        regAccountEntity.Pwd = loginView.txtPwd.text;
        regAccountEntity.ChannelId = 1;

        string accountJson = JsonMapper.ToJson(regAccountEntity);

        string url = $"{GlobalInit.WebAccountUrl}api/account";
        NetWorkHttp.Instance.SendData(url, LoginCallBack, isPost: true, json: accountJson);

    }

    private void LoginCallBack(CallBackArgs args)
    {
        if (args.HasError)
        {
            Debug.Log("登录失败:" + args.ErrorMsg);
        }
        else
        {
            Debug.Log("登录成功: Id = " + args.RetData);
        }
    }

    public void OpenLoginView()
    {
        loginView = UIViewUtil.Instance.OpenWindow(WindowUIType.Login).GetComponent<UILoginView>();
    }

    public void OpenRegView()
    {
        regView = UIViewUtil.Instance.OpenWindow(WindowUIType.Reg).GetComponent<UIRegView>();
    }



    public override void Dispose()
    {
        base.Dispose();
        UIDispatcher.Instance.RemoveEventListener(ConstDefine.UILoginView_BtnLogin, LoginViewBtnLoginClick);
        UIDispatcher.Instance.RemoveEventListener(ConstDefine.UILoginView_BtnToReg, LoginViewBtnToRegClick);
        UIDispatcher.Instance.RemoveEventListener(ConstDefine.UIRegView_BtnReg, RegViewBtnRegClick);
        UIDispatcher.Instance.RemoveEventListener(ConstDefine.UIRegView_BtnToLogin, RegViewBtnToLoginClick);
    }
    
}

[Serializable]
public class RequestAccountEntity
{
    /// <summary>
    /// 类型
    /// </summary>
    public int Type { get; set; }
    public string? UserName { get; set; }
    public string? Pwd { get; set; }
    public int ChannelId { get; set; }
}