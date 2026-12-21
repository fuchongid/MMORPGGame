using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIViewMgr : Singleton<UIViewMgr>
{
    private Dictionary<WindowUIType, ISystemCtrl> m_SystemCtrlDic = new Dictionary<WindowUIType, ISystemCtrl>();
    
    public UIViewMgr()
    {
        //注册视图控制器
        m_SystemCtrlDic.Add(WindowUIType.Reg, AccountCtrl.Instance);
        m_SystemCtrlDic.Add(WindowUIType.Login, AccountCtrl.Instance);

    }

    /// <summary>
    /// 打开视图
    /// </summary>
    /// <param name="uiType"></param>
    public void OpenWindow(WindowUIType uiType)
    {
        m_SystemCtrlDic[uiType].OpenView(uiType);
    }
}
