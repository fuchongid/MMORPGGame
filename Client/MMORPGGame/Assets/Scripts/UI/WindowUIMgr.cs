/*
 2 * ==============================================================================
 3 *
 4 * Filename: WindowUIMgr.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-25 16:53:05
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
/// 弹窗ui管理器
/// </summary>
public class WindowUIMgr : Singleton<WindowUIMgr>
{
    #region WindowUIType 窗口类型
    /// <summary>
    /// 窗口类型
    /// </summary>
    public enum WindowUIType
    {
        /// <summary>
        /// 登录窗口
        /// </summary>
        Login,
        /// <summary>
        /// 注册窗口
        /// </summary>
        Register,


    }
    #endregion

    #region WindowUIContainerType UI容器类型
    /// <summary>
    /// UI容器类型
    /// </summary>
    public enum WindowUIContainerType
    {
        TL,
        TR,
        BL,
        BR,
        Center,
    }
    #endregion
    
    #region WindowShowStyle 窗口的打开方式
    /// <summary>
    /// 窗口打开方式
    /// </summary>
    public enum WindowShowStyle
    {   
        /// <summary>
        /// 正常打开
        /// </summary>
        Normal,
        /// <summary>
        /// 从中间放大
        /// </summary>
        CenterToBig,
        /// <summary>
        /// 从上往下
        /// </summary>
        FromTop,
        /// <summary>
        /// 从下往上
        /// </summary>
        FromDown,
        /// <summary>
        /// 从左往右
        /// </summary>
        FromLeft,
        /// <summary>
        /// 从右往左
        /// </summary>
        FromRight,
    }
    #endregion
    
    #region LoadWindow 加载窗口
    /// <summary>
    /// 加载窗口
    /// </summary>
    public GameObject LoadWindow(WindowUIType uiType, WindowUIContainerType containerType = WindowUIContainerType.Center, WindowShowStyle showStyle = WindowShowStyle.Normal)
    {
        GameObject obj = null;
        switch(uiType)
        {
            case WindowUIType.Login:
                obj = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.UIWindow, "PanelLogin", cache:true);
            break;

            case WindowUIType.Register:
                obj =ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.UIWindow, "PanelReg", cache:true);
            break;
        }

        Transform transParent = null;
        switch(containerType)
        {
            case WindowUIContainerType.Center:
                transParent = SceneUIMgr.Instance.CurrentUIScene.ContainerCenter;
            break;

        }

        obj.transform.parent = transParent;
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localScale = Vector3.one;
        //克隆完成之后先禁用，需要开始打开效果动画
        obj.SetActive(false);
        StartShowWindow(obj, showStyle, true);
        return obj;
    }
    #endregion

    private void StartShowWindow(GameObject obj, WindowShowStyle showStyle, bool isOpen)
    {
        switch(showStyle)
        {
            case WindowShowStyle.Normal:
                showNormal(obj, isOpen);
            break;
            case WindowShowStyle.CenterToBig:
            
            break;
            case WindowShowStyle.FromTop:
            
            break;
            case WindowShowStyle.FromDown:
            
            break;
            case WindowShowStyle.FromLeft:
            
            break;
            case WindowShowStyle.FromRight:
            
            break;

        }
    }

    #region 各种打开效果

    /// <summary>
    /// 销毁窗口
    /// </summary>
    /// <param name="obj"></param>
    private void DestroyWindow(GameObject obj)
    {
        GameObject.Destroy(obj);
    }

    private void showNormal(GameObject obj, bool isOpen)
    {
        if(isOpen)
        {
            obj.SetActive(true);
        }
        else
        {
            DestroyWindow(obj);
        }
    }

    #endregion

    /// <summary>
    /// 中间变大
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="isOpen"></param>
    private void showCenterToBig(GameObject obj, bool isOpen)
    {

        if(isOpen)
        {
            obj.SetActive(true);
        }
        else
        {
            DestroyWindow(obj);
        }
    }

}
