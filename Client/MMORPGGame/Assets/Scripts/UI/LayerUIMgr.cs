/*
 2 * ==============================================================================
 3 *
 4 * Filename: LayerUIMgr.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-29 00:53:29
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;



/// <summary>
/// UI层级管理器
/// </summary>
public class LayerUIMgr : Singleton<LayerUIMgr>
{
    /// <summary>
    /// 层级深度
    /// </summary>
    // private int  m_UIPanelDepth = 200;

    /// <summary>
    /// 设置层级
    /// </summary>
    public void SetLayer(GameObject obj)
    {
        //直接放到最上面
        obj.transform.SetAsLastSibling();

        // m_UIPanelDepth += 1;
        // Transform parentTrans = obj.transform.parent;
        // UIWindowBase[] panels = parentTrans.GetComponentsInChildren<UIWindowBase>();
        // foreach(UIWindowBase panel in panels)
        // {
        //     Debug.Log("panel name:" + panel.name);
        // }

        // for(int i = 0; i < panels.Length; i++)
        // {
        //     UIWindowBase panel = panels[i];
        //     if(panel)
        //     {
        //         int depth = panel.transform.GetSiblingIndex() + m_UIPanelDepth;
        //         panel.transform.SetSiblingIndex(depth);
        //     }
        // }

    }

    public void Reset()
    {
        
    }

}
