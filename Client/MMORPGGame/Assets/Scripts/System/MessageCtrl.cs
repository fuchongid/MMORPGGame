using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageCtrl : SystemCtrlBase<MessageCtrl>
{
    private UIMessageView m_messageView;
    public void Show(string title, string message, MessageViewType msgType, Action okAction = null, Action cancelAction = null)
    {
        GameObject obj = null;
        if (m_messageView == null)
        {
            //如果窗口没有创建
            obj = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.UIWindow, "pan_Message", cache: true);
            if (obj == null)
                return;

            Transform transParent = UISceneCtrl.Instance.CurrentUIScene.ContainerCenter;
            obj.transform.SetParent(transParent);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one;
            //把 UI 对象的尺寸重置为“由锚点决定”的零增量状态，通常用于让新实例化的 UI 面板在挂到父节点后，先清空预制体可能带有的尺寸偏移，再交由后续布局（锚点拉伸或 Layout 组件）决定实际大小。
            obj.GetComponent<RectTransform>().sizeDelta = Vector2.zero;

            m_messageView = obj.GetComponent<UIMessageView>();

        }

        if (m_messageView != null)
        {
            m_messageView.Show(title, message, msgType, okAction, cancelAction);
        }
    }

    public void Hide()
    {
        if (m_messageView != null)
        {
            m_messageView.Hide();
        }
    }

    
}
