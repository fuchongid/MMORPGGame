/*
 2 * ==============================================================================
 3 *
 4 * Filename: ResourcesMgr.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-24 16:41:28
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;

public class ResourcesMgr : Singleton<ResourcesMgr>
{
    /// <summary>
    /// 预设表(预设的集合)
    /// </summary>
    private Hashtable m_PrefabTable;

    public ResourcesMgr()
    {
        m_PrefabTable = new Hashtable();
    }

    public enum ResourcesType
    {
        /// <summary>
        /// 场景UI
        /// </summary>
        UIScene,
        /// <summary>
        /// 窗口
        /// </summary>
        UIWindow,
        /// <summary>
        /// UI组件
        /// </summary>
        UIComponent,
        /// <summary>
        /// 角色
        /// </summary>
        Role,
        /// <summary>
        /// 特效
        /// </summary>
        Effect,
        

    }

    #region Load加载资源
    /// <summary>
    /// 实例化预设体
    /// </summary>
    /// <param name="type"> 资源类型(用于选择文件夹) </param>
    /// <param name="path"> 资源路径 </param>
    /// <param name="cache">是否缓存</param>
    /// <returns>预设克隆体</returns>
    public GameObject Load(ResourcesType type, string path, bool cache = true)
    {
        
        GameObject obj = null;
        if(m_PrefabTable.Contains(path))
        {
            Debug.Log("资源是从缓存中加载的");
            obj = m_PrefabTable[path] as GameObject;
        }
        else
        {
            StringBuilder sbr = new StringBuilder();
            switch(type)
            {
                case ResourcesType.UIScene:
                    sbr.Append("UIPrefab/UIScene/");
                break;
                case ResourcesType.UIWindow:
                    sbr.Append("UIPrefab/UIWindows/");
                break;
                case ResourcesType.UIComponent:
                    sbr.Append("UIPrefab/UIComponent/");
                    break;
                case ResourcesType.Role:
                    sbr.Append("RolePrefab/");
                break;
                case ResourcesType.Effect:
                    sbr.Append("EffectPrefab/");
                break;
                
            }

            sbr.Append(path);
            //Debug.LogFormat("sbr = {0}", sbr);

            obj = Resources.Load(sbr.ToString()) as GameObject;
            if(cache == true)
            {
                m_PrefabTable.Add(path, obj);
            }

        }

        

        return GameObject.Instantiate(obj);
    }
    #endregion

    /// <summary>
    /// 释放资源
    /// </summary>
    public override void Dispose()
    {
        base.Dispose();

        m_PrefabTable.Clear();

        //把未使用的资源进行释放
        Resources.UnloadUnusedAssets();
    }

}
