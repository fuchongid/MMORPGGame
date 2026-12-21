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
    public void AddEventListener(X btnKey, OnActionHandler handler)
    {
        if (dic.ContainsKey(btnKey))
        {
            dic[btnKey].Add(handler);
        }
        else
        {
            List<OnActionHandler> lstHandler = new List<OnActionHandler>();
            lstHandler.Add(handler);
            dic.Add(btnKey, lstHandler);
        }
    }

    /// <summary>
    /// 移除监听
    /// </summary>
    public void RemoveEventListener(X btnKey, OnActionHandler handler)
    {
        if (dic.ContainsKey(btnKey))
        {
            dic[btnKey].Remove(handler);
            if (dic[btnKey].Count == 0)
            {
                dic.Remove(btnKey);
            }
        }
    }

    /// <summary>
    /// 派发
    /// </summary>
    public void Dispatch(X btnKey, P param)
    {
        if (dic.ContainsKey(btnKey))
        {
            List<OnActionHandler> lstHandler = dic[btnKey];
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
    /// <param name="btnKey"></param>
    public void Dispatch(X btnKey)
    {
        Dispatch(btnKey, null);
    }



    //虚方法可以被子类继承
    public virtual void Dispose()
    {

    }
}
