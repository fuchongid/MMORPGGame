/*
 2 * ==============================================================================
 3 *
 4 * Filename: BoxCtrl.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-19 00:04:41
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxCtrl____1111111 : MonoBehaviour
{
    /// <summary>
    /// 声明一个委托
    /// </summary>
    public System.Action<GameObject> OnHit;
    void Start()
    {
        //添加对OnChange的监听
        TestSceneCtrl.Instance.OnChange += Change;
    }

    void OnDestroy() 
    {
        //移除对OnChange的监听
        try
        {

            TestSceneCtrl.Instance.OnChange -= Change;
        }
        catch { }
    }

    private void Change()
    {
        transform.localScale = new Vector3(Random.Range(0.5f, 1.5f), Random.Range(0.5f, 1.5f), Random.Range(0.5f, 1.5f));
    }

    void Update()
    {

    }

    public void Hit()
    {
        if(OnHit != null)
        {
            //箱子被点击触发委托
            OnHit(gameObject);
        }
    }
}
