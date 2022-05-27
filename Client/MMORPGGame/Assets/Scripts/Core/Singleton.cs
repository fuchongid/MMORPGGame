/*
 2 * ==============================================================================
 3 *
 4 * Filename: Singleton.cs
 5 * Description: 单例基类
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-24 16:45:17
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 单例基类
/// </summary>
/// <typeparam name="T">单例类型</typeparam>
public class Singleton<T> : IDisposable where T:new()
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if(instance == null)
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

}
