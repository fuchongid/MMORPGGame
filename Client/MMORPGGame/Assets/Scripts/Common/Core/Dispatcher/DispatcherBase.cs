using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 
/// </summary>
/// <typeparam name="T">子类类型</typeparam>
/// <typeparam name="P">事件参数类型</typeparam>
/// <typeparam name="X">字典key的类型</typeparam>
public class DispatcherBase<T, P, X> : IDisposable 
    where T : new()
    where P : class
{
    #region 单例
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
    #endregion

    //事件原型
    public delegate void OnActionHandler(P p);
    private Dictionary<X, List<OnActionHandler>> dic = new Dictionary<X, List<OnActionHandler>>();

    /// <summary>
    /// 添加监听
    /// </summary>
    public void AddEventListener(X eventKey, OnActionHandler handler)
    {
        if (dic.ContainsKey(eventKey))
        {
            dic[eventKey].Add(handler);
        }
        else
        {
            List<OnActionHandler> lstHandler = new List<OnActionHandler>();
            lstHandler.Add(handler);
            dic.Add(eventKey, lstHandler);
        }
    }

    /// <summary>
    /// 移除监听
    /// </summary>
    public void RemoveEventListener(X eventKey, OnActionHandler handler)
    {
        if (dic.ContainsKey(eventKey))
        {
            dic[eventKey].Remove(handler);
            if (dic[eventKey].Count == 0)
            {
                dic.Remove(eventKey);
            }
        }
    }

    /// <summary>
    /// 派发
    /// </summary>
    public void Dispatch(X eventKey, P param)
    {
        if (dic.ContainsKey(eventKey))
        {
            List<OnActionHandler> lstHandler = dic[eventKey];
            if (lstHandler != null && lstHandler.Count > 0)
            {
                for (int i = 0; i < lstHandler.Count; i++)
                {
                    if (lstHandler[i] != null)
                    {
                        lstHandler[i].Invoke(param);
                    }
                }
            }
        }
    }

    /// <summary>
    /// 派发(无参数重载)
    /// </summary>
    /// <param name="eventKey"></param>
    public void Dispatch(X eventKey)
    {
        Dispatch(eventKey, null);
    }



    //虚方法可以被子类继承
    public virtual void Dispose()
    {

    }
}
