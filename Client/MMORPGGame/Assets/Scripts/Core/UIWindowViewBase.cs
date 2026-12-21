using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIWindowViewBase : UIViewBase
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
    /// 视图关闭后的委托
    /// </summary>
    public Action OnViewClose;

    public virtual void Close()
    {
        UIViewUtil.Instance.CloseWindow(WinUIType);
    }

    protected override void OnBtnClick(Button btn)
    {
        base.OnBtnClick(btn);
        if(btn.name.Equals("btn_Close", StringComparison.CurrentCultureIgnoreCase))
        {
            Close();
        }
    }

    /// <summary>
    /// 销毁之前执行
    /// </summary>
    override protected void BeforeOnDestroy()
    {
        ////销毁之前判断
        //if (NextOpenWindow != WindowUIType.None)
        //{
        //    GameObject obj = WindowUIMgr.Instance.OpenWindow(NextOpenWindow);
        //}

        base.BeforeOnDestroy();
        if(OnViewClose != null)
        {
            OnViewClose();
        }
    }
}
