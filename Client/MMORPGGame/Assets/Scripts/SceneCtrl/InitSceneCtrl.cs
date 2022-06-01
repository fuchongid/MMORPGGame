/*
 2 * ==============================================================================
 3 *
 4 * Filename: InitSceneCtrl.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-31 16:22:39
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
public class InitSceneCtrl : MonoBehaviour
{
    
    void Start()
    {
        StartCoroutine(LoadLogOn());
    }

    
    private IEnumerator LoadLogOn()
    {
        yield return new WaitForSeconds(1.2f);
        SceneMgr.Instance.LoadToLogin();
        
        
    }
}
