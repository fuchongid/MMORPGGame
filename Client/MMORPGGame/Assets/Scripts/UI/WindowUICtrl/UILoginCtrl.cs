/*
 2 * ==============================================================================
 3 *
 4 * Filename: UILoginCtrl.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-25 20:42:03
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
/// 登录界面控制器
/// </summary>
public class UILoginCtrl : UIWindowBase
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
    /// 输入提示
    /// </summary>
    [SerializeField]
    private Text m_TxtTip;

    // public delegate void OnClick(GameObject gb);
    #region OnBtnClick 重写基类的虚方法
    /// <summary>
    /// 重写基类的虚方法
    /// </summary>
    /// <param name="btn"></param>
    override protected void OnBtnClick(Button btn)
    {
        switch(btn.name)
        {
            case "BtnLogin":
                //直接登录
                Login();
            break;

            case "BtnToReg":
                ToReg();
            break;
        }

    }
    #endregion

    private void ToReg()
    {
        this.Close();
        m_NextOpenWindow = WindowUIType.Reg;
    }

    private void Login()
    {
        string userName = this.m_InputUserName.text.Trim();
        string password = this.m_InputPassword.text.Trim();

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

        string oldUsername = PlayerPrefs.GetString(GlobalInit.MMO_USERNAME);
        string oldPassword = PlayerPrefs.GetString(GlobalInit.MMO_PASSWORD);

        if(oldUsername != userName || oldPassword != password)
        {
            m_TxtTip.text = "用户名或密码错误！！！";
            return;
        }
        else
        {
            m_TxtTip.text = "";
        }

        GlobalInit.Instance.CurRoleNickName = userName;

        SceneMgr.Instance.LoadToCity();
    }

    

}
