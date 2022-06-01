/*
 2 * ==============================================================================
 3 *
 4 * Filename: UIWindowBase.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-26 23:40:28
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
/// 弹窗基类
/// </summary>
public class UIWindowBase : UIBase
{
    //-----------------       所有窗口控制的参数放到窗口基类中定义， 这些参数需要让窗口自己去控制，而不是在外面设置   -----------------

    /// <summary>
    /// 挂点类型
    /// </summary>
    [SerializeField]
    public WindowUIContainerType containerType = WindowUIContainerType.Center;
    /// <summary>
    /// 打开方式
    /// </summary>
    [SerializeField]
    public WindowShowStyle showStyle = WindowShowStyle.CenterToBig;

    /// <summary>
    /// 打开或关闭动画效果持续时间
    /// </summary>
    [SerializeField]
    public float duration = 0.2f;

    /// <summary>
    /// 当前窗口的窗口类型
    /// </summary>
    [HideInInspector]
    public WindowUIType WinUIType;

    /// <summary>
    /// 此窗口关闭后，下一个需要打开的窗口(自动打开)
    /// </summary>
    [SerializeField]
    protected WindowUIType m_NextOpenWindow = WindowUIType.None;

    protected virtual void Close()
    {
        WindowUIMgr.Instance.CloseWindow(WinUIType);
    }

    
    override protected void BeforeOnDestroy()
    {
        //销毁之前判断
        if(m_NextOpenWindow != WindowUIType.None)
        {
            GameObject obj = WindowUIMgr.Instance.OpenWindow(m_NextOpenWindow);
        }

    }
}
