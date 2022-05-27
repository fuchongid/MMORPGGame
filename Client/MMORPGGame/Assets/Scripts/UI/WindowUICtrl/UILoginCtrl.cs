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
    // public delegate void OnClick(GameObject gb);
    override protected void OnAwake()
    {
        base.OnAwake();
    }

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
                Debug.Log("登录游戏");
            break;

            case "BtnToReg":
                ToReg();
            break;
        }

    }
    #endregion

    private void ToReg()
    {
        Destroy(gameObject);
        GameObject obj = WindowUIMgr.Instance.LoadWindow(WindowUIMgr.WindowUIType.Register);
    }
    

}
