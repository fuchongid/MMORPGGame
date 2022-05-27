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


public class UISceneLoginCtrl : UISceneBase
{
    override protected void OnStart()
    {
        base.OnStart();
        //克隆出物体
        GameObject obj = WindowUIMgr.Instance.LoadWindow(WindowUIMgr.WindowUIType.Login);
    }

    
}
