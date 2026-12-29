using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 系统控制器基类
/// </summary>
public class SystemCtrlBase<T> : IDisposable where T : new()
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new T();
            }
            return instance;
        }
    }

    //虚方法可以被子类继承
    public virtual void Dispose()
    {

    }

    /// <summary>
    /// 提示框
    /// </summary>
    /// <param name="title"></param>
    /// <param name="message"></param>
    /// <param name="msgType"></param>
    /// <param name="okAction"></param>
    /// <param name="cancelAction"></param>
    protected void ShowMessage(string title, string message, MessageViewType msgType, Action okAction = null, Action cancelAction = null)
    {
        MessageCtrl.Instance.Show(title, message, msgType, okAction, cancelAction);
    }
    
    /// <summary>
    /// 添加监听
    /// </summary>
    /// <param name="btnKey"></param>
    /// <param name="handler"></param>
    protected void AddEventListener(string btnKey, DispatcherBase<UIDispatcher, object[], string>.OnActionHandler handler)
    {
        UIDispatcher.Instance.AddEventListener(btnKey, handler);
    }
    /// <summary>
    /// 移除监听
    /// </summary>
    /// <param name="btnKey"></param>
    /// <param name="handler"></param>
    protected void RemoveEventListener(string btnKey, DispatcherBase<UIDispatcher, object[], string>.OnActionHandler handler)
    {
        UIDispatcher.Instance.RemoveEventListener(btnKey, handler);
    }

    /// <summary>
    /// 打印日志
    /// </summary>
    /// <param name="message"></param>
    public static void Log(object message)
    {
        AppDebug.Log(message);
    }

    /// <summary>
    /// 打印错误日志
    /// </summary>
    /// <param name="message"></param>
    public static void LogError(object message)
    {
        AppDebug.LogError(message);
    }

}