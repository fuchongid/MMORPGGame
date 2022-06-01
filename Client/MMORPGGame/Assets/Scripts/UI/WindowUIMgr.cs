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
using DG.Tweening;

/// <summary>
/// 弹窗ui管理器
/// </summary>
public class WindowUIMgr : Singleton<WindowUIMgr>
{
    private IDictionary<WindowUIType, UIWindowBase> m_DicWindow = new Dictionary<WindowUIType, UIWindowBase>();
    
    #region OpenWindow 打开窗口
    /// <summary>
    /// 打开窗口
    /// </summary>
    /// <param name="uiType">窗口类型</param>
    /// <returns></returns>
    public GameObject OpenWindow(WindowUIType uiType)
    {
        if(uiType == WindowUIType.None)
        {
            return null;
        }

        GameObject obj = null;
        UIWindowBase windowBase;
        if(!m_DicWindow.ContainsKey(uiType))
        {
            //如果窗口没有创建
            string panelName = string.Format("Panel{0}", uiType.ToString());
            obj = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.UIWindow, panelName, cache:true);
            if(obj == null) 
                return null;
            windowBase = obj.GetComponent<UIWindowBase>();
            if(windowBase == null)
                return null;

            m_DicWindow.Add(uiType, windowBase);
            windowBase.WinUIType = uiType;

            Transform transParent = null;
            switch(windowBase.containerType)
            {
                case WindowUIContainerType.Center:
                    transParent = SceneUIMgr.Instance.CurrentUIScene.ContainerCenter;
                break;

            }

            obj.transform.SetParent(transParent);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one;
        }
        else
        {
            obj = m_DicWindow[uiType].gameObject;
            windowBase = obj.GetComponent<UIWindowBase>();
        }

        //层级管理(添加到父类容器之后再层级管理)
        LayerUIMgr.Instance.SetLayer(obj);

        //获得窗口之后先禁用，需要开始打开效果动画
        obj.SetActive(false);
        StartShowWindow(windowBase, true);
        return obj;
    }
    #endregion

    #region OpenWindow 关闭窗口
    /// <summary>
    /// 关闭窗口
    /// </summary>
    /// <value></value>
    public void CloseWindow(WindowUIType uiType)
    {
        if(m_DicWindow.ContainsKey(uiType))
        {
            // UIWindowBase windowBase;
            // m_DicWindow.TryGetValue(uiType, out windowBase);
            // StartShowWindow(windowBase, false);
            StartShowWindow(m_DicWindow[uiType], false);
        }

    }
    #endregion

    /// <summary>
    /// 开始打开窗口
    /// </summary>
    /// <param name="windowBase"></param>
    /// <param name="isOpen">是否打开</param>
    private void StartShowWindow(UIWindowBase windowBase, bool isOpen)
    {
        // Debug.Log("showStyle = " + showStyle);
        switch(windowBase.showStyle)
        {
            case WindowShowStyle.Normal:
                showNormal(windowBase, isOpen);
                break;
            case WindowShowStyle.CenterToBig:
                showCenterToBig(windowBase, isOpen);
                break;
            case WindowShowStyle.FromTop:
            case WindowShowStyle.FromDown:
            case WindowShowStyle.FromLeft:
            case WindowShowStyle.FromRight:
                showFromDir(windowBase, windowBase.showStyle, isOpen);
                break;
            default:
                break;

        }
    }

    #region 各种打开效果

    /// <summary>
    /// 销毁窗口
    /// </summary>
    /// <param name="obj"></param>
    private void DestroyWindow(UIWindowBase windowBase)
    {
        Debug.Log("WindowUIMgr: destroyWindow");
        m_DicWindow.Remove(windowBase.WinUIType);
        GameObject.Destroy(windowBase.gameObject);
    }

    /// <summary>
    /// 正常打开
    /// </summary>
    /// <param name="windowBase"></param>
    /// <param name="isOpen"></param>
    private void showNormal(UIWindowBase windowBase, bool isOpen)
    {
        if(isOpen)
        {
            windowBase.gameObject.SetActive(true);
        }
        else
        {
            DestroyWindow(windowBase);
        }
    }

    

    /// <summary>
    /// 中间变大
    /// </summary>
    /// <param name="windowBase"></param>
    /// <param name="isOpen"></param>
    private void showCenterToBig(UIWindowBase windowBase, bool isOpen)
    {
        Vector3 startScale;
        Vector3 endScale;
        if(isOpen)
        {
            startScale = Vector3.zero;
            endScale = Vector3.one;
        }
        else
        {
            startScale = Vector3.one;
            endScale = Vector3.zero;
        }

        windowBase.transform.localScale = startScale;
        windowBase.transform.DOScale(endScale, windowBase.duration).SetEase(Ease.OutExpo).OnComplete(()=>{
                                                    if(!isOpen)
                                                    {
                                                        DestroyWindow(windowBase);
                                                    }
                                                });
        windowBase.gameObject.SetActive(true);

    }

    /// <summary>
    /// 从不同的方向打开
    /// </summary>
    /// <param name="windowBase"></param>
    /// <param name="dirType">0=从上，1=从下，2=从左，3=从右</param>
    /// <param name="isOpen"></param>
    private void showFromDir(UIWindowBase windowBase, WindowShowStyle dirType, bool isOpen)
    {
        Vector3 startPos;
        Vector3 endPos;
        Vector3 fromPos;
        switch(dirType)
        {
            case WindowShowStyle.FromTop:
                fromPos = new Vector3(0, 1000, 0);
                break;
            case WindowShowStyle.FromDown:
                fromPos = new Vector3(0, -1000, 0);
                break;
            case WindowShowStyle.FromLeft:
                fromPos = new Vector3(-1400, 0, 0);
                break;
            case WindowShowStyle.FromRight:
                fromPos = new Vector3(1400, 0, 0);
                break;
            default:
                fromPos = new Vector3(0, 1000, 0);
                break;
        }

        if(isOpen)
        {
            startPos = fromPos;
            endPos = Vector3.zero;
        }
        else
        {
            startPos = Vector3.zero;
            endPos = fromPos;
        }

        windowBase.transform.localPosition = startPos;
        windowBase.transform.DOLocalMove(endPos, windowBase.duration).SetEase(Ease.OutExpo).OnComplete(()=>{
                                                    if(!isOpen)
                                                    {
                                                        DestroyWindow(windowBase);
                                                    }
                                                });
        

        windowBase.gameObject.SetActive(true);

    }

    #endregion
    

}
