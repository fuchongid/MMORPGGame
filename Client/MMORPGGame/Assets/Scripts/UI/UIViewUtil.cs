using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;

/// <summary>
/// 弹窗ui管理器
/// </summary>
public class UIViewUtil : Singleton<UIViewUtil>
{
    private IDictionary<WindowUIType, UIWindowViewBase> m_DicWindow = new Dictionary<WindowUIType, UIWindowViewBase>();
    
    #region OpenWindow 打开窗口
    /// <summary>
    /// 打开窗口
    /// </summary>
    /// <param name="uiType">窗口类型</param>
    /// <returns></returns>
    public GameObject OpenWindow(WindowUIType uiType, Action OnShow = null)
    {
        if(uiType == WindowUIType.None)
        {
            return null;
        }

        GameObject obj = null;
        UIWindowViewBase windowBase;
        if(!m_DicWindow.ContainsKey(uiType))
        {
            //如果窗口没有创建
            string panelName = string.Format("pan_{0}", uiType.ToString());
            obj = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.UIWindow, panelName, cache:true);
            if(obj == null) 
                return null;
            windowBase = obj.GetComponent<UIWindowViewBase>();
            if(windowBase == null)
                return null;

            if(OnShow != null)
            {
                windowBase.OnShow = OnShow;
            }

            m_DicWindow.Add(uiType, windowBase);
            windowBase.WinUIType = uiType;

            Transform transParent = null;
            switch(windowBase.containerType)
            {
                case WindowUIContainerType.Center:
                    transParent = UISceneCtrl.Instance.CurrentUIScene.ContainerCenter;
                break;

            }

            obj.transform.SetParent(transParent);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one;
            obj.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
        }
        else
        {
            obj = m_DicWindow[uiType].gameObject;
            windowBase = obj.GetComponent<UIWindowViewBase>();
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
            StartShowWindow(m_DicWindow[uiType], false);
        }

    }
    #endregion

    /// <summary>
    /// 开始打开窗口
    /// </summary>
    /// <param name="windowBase"></param>
    /// <param name="isOpen">是否打开</param>
    private void StartShowWindow(UIWindowViewBase windowBase, bool isOpen)
    {
        Debug.Log("isOpen = " + isOpen);
        switch (windowBase.showStyle)
        {
            case WindowShowStyle.Normal:
                showNormal(windowBase, isOpen);
                break;
            case WindowShowStyle.CenterToBig:
                ShowCenterToBig(windowBase, isOpen);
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
    private void DestroyWindow(UIWindowViewBase windowBase)
    {
        //Debug.Log("WindowUIMgr: destroyWindow " + windowBase.WinUIType.ToString());
        m_DicWindow.Remove(windowBase.WinUIType);
        GameObject.Destroy(windowBase.gameObject);
    }

    /// <summary>
    /// 正常打开
    /// </summary>
    /// <param name="windowBase"></param>
    /// <param name="isOpen"></param>
    private void showNormal(UIWindowViewBase windowBase, bool isOpen)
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
    private void ShowCenterToBig(UIWindowViewBase windowBase, bool isOpen)
    {
        windowBase.transform.localScale = Vector3.zero;
        windowBase.gameObject.SetActive(true);
        //OnComplete 正放完毕
        //OnRewind 倒放完毕
        windowBase.transform.DOScale(Vector3.one, windowBase.duration)
            .SetAutoKill(false)
            .SetEase(Ease.InOutBack)
            .Pause()
            .OnRewind(() =>
        {
            DestroyWindow(windowBase);
        });


        if (isOpen)
        {
            windowBase.transform.DOPlayForward();
        }
        else
        {
            windowBase.transform.DOPlayBackwards();
        }
    }

    /// <summary>
    /// 从不同的方向打开
    /// </summary>
    /// <param name="windowBase"></param>
    /// <param name="dirType">0=从上，1=从下，2=从左，3=从右</param>
    /// <param name="isOpen"></param>
    private void showFromDir(UIWindowViewBase windowBase, WindowShowStyle dirType, bool isOpen)
    {
        Vector3 fromPos;
        switch (dirType)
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

        windowBase.gameObject.SetActive(true);
        windowBase.transform.localPosition = fromPos;
        windowBase.transform.DOLocalMove(Vector3.zero, windowBase.duration)
            .SetAutoKill(false)
            .SetEase(Ease.InOutBack)
            .Pause()
            .OnRewind(() =>
        {
            DestroyWindow(windowBase);
        });

        if (isOpen)
        {
            windowBase.transform.DOPlayForward();
        }
        else
        {
            windowBase.transform.DOPlayBackwards();
        }

  
    }

    #endregion


}
