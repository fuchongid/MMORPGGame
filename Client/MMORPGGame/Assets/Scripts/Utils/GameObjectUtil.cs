/*
 2 * ==============================================================================
 3 *
 4 * Filename: GameObjectUtil.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-27 21:01:08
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
/// 类简介
/// </summary>
public static class GameObjectUtil
{
    /// <summary>
    /// 获取或者创建组件(没有就创建)
    /// </summary>
    /// <param name="obj"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static T GetOrCreatComponent<T>(this GameObject obj) where T : MonoBehaviour
    {
        T t = obj.GetComponent<T>();
        if(t == null)
        {
            t = obj.AddComponent<T>();
        }
        return t;
    }


    /**
    /// <summary>
    /// 判断GameObject是否是预制体资源的实例。
    /// 如果是则返回 `true` ，如果不是则返回 `false` 。
    /// </summary>
    /// <param name="gameObject">UnityEngine.GameObject</param>
    /// <param name="includeMissingAsset">是否将丢失预制体关联的GameObject视为预制体实例？</param>
    /// <returns></returns>
    public static bool IsPrefabInstance(UnityEngine.GameObject gameObject, bool includeMissingAsset = true)
    {
    #if UNITY_EDITOR
        if (!gameObject)
        {
            return false;
        }

        var type = UnityEditor.PrefabUtility.GetPrefabAssetType(gameObject);
        if (type == UnityEditor.PrefabAssetType.NotAPrefab || (!includeMissingAsset && type == UnityEditor.PrefabAssetType.MissingAsset))
        {
            return false;
        }

        var status = UnityEditor.PrefabUtility.GetPrefabInstanceStatus(gameObject);
        if (status == UnityEditor.PrefabInstanceStatus.NotAPrefab)
        {
            return false;
        }

        return true;
    #else
        return false;
    #endif
    }
    */
}
