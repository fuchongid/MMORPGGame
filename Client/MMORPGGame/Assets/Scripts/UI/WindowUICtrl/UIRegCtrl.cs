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
                Debug.Log("注册游戏..");
            break;
        }
    }

    private void ToLogin()
    {
        Destroy(gameObject);
        GameObject obj = WindowUIMgr.Instance.LoadWindow(WindowUIMgr.WindowUIType.Login);
    }


}
