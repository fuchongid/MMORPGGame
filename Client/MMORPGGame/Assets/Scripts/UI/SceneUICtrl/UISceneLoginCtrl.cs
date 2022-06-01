/*
 2 * ==============================================================================
 3 *
 4 * Filename: UISceneLoginCtrl.cs
 5 * Description: 登录场景控制器
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-25 16:41:54
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 登录场景UI控制器
/// </summary>
public class UISceneLoginCtrl : UISceneBase
{
    override protected void OnStart()
    {
        base.OnStart();
        //开启协程
        StartCoroutine(OpenLoginWindow());
    }

    private IEnumerator OpenLoginWindow()
    {
        //协程
        yield return new WaitForSeconds(0.2f);
        //默认打开登录窗口
        GameObject obj = WindowUIMgr.Instance.OpenWindow(WindowUIType.Login);
    }

    void Update() 
    {
        // if(Input.GetKeyUp(KeyCode.O))
        // {
        //     GameObject obj = WindowUIMgr.Instance.OpenWindow(WindowUIType.Login);
        // }
        // else if(Input.GetKeyUp(KeyCode.P))
        // {
        //     WindowUIMgr.Instance.CloseWindow(WindowUIType.Login);
        // }
    }
    
}
