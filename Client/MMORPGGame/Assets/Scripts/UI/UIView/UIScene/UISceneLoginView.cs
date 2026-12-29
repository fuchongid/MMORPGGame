using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 登录场景 UI视图
/// </summary>
public class UISceneLoginView : UISceneViewBase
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
        //UIViewMgr.Instance.OpenWindow(WindowUIType.Login);
        AccountCtrl.Instance.QuickLogin();
    }
}
