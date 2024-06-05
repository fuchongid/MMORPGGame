/*
 2 * ==============================================================================
 3 *
 4 * Filename: UIRegCtrl.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-25 20:43:23
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 注册界面控制器
/// </summary>
public class UIRegCtrl : UIWindowBase
{
    /// <summary>
    /// 名称框
    /// </summary>
    [SerializeField]
    private InputField m_InputUserName;
    /// <summary>
    /// 密码框
    /// </summary>
    [SerializeField]
    private InputField m_InputPassword;

    /// <summary>
    /// 确认密码框
    /// </summary>
    [SerializeField]
    private InputField m_InputPassword2;

    /// <summary>
    /// 输入提示
    /// </summary>
    [SerializeField]
    private Text m_TxtTip;

    //第一种传入点击对象
    override protected void OnBtnClick(Button btn)
    {
        switch(btn.name)
        {
            case "BtnToLogin":
                //返回登录
                ToLogin();
            break;

            case "BtnReg":
                //直接注册
                Reg();
            break;
        }
    }

    /// <summary>
    /// 去登录窗口
    /// </summary>
    private void ToLogin()
    {
        this.Close();
        m_NextOpenWindow = WindowUIType.Login;
    }


    private void Reg()
    {
        string userName = m_InputUserName.text.Trim();
        string password = m_InputPassword.text.Trim();
        string password2 = m_InputPassword2.text.Trim();

        if(string.IsNullOrEmpty(userName))
        {
            this.m_TxtTip.text = "请输入用户名";
            return;
        }

        if(string.IsNullOrEmpty(password))
        {
            this.m_TxtTip.text = "请输入密码";
            return;
        }

        if(string.IsNullOrEmpty(password2))
        {
            this.m_TxtTip.text = "请输入确认密码";
            return;
        }

        if(password != password2)
        {
            this.m_TxtTip.text = "确认密码与密码不一致";
            return;
        }

        PlayerPrefs.SetString(GlobalInit.MMO_USERNAME, userName);
        PlayerPrefs.SetString(GlobalInit.MMO_PASSWORD, password);

        GlobalInit.Instance.CurRoleNickName = userName;

        SceneMgr.Instance.LoadToCity();
    }

}
