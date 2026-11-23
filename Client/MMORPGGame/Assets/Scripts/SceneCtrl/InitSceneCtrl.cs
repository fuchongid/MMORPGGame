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
