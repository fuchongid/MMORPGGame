/*
 2 * ==============================================================================
 3 *
 4 * Filename: LoginSceneCtrl.cs
 5 * Description: 登录场景控制器
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-24 16:33:44
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginSceneCtrl : MonoBehaviour
{

    GameObject obj;
    void Awake() 
    {
        obj = SceneUIMgr.Instance.LoadSceneUI(SceneUIMgr.SceneUIType.Login);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // if(Input.GetKeyUp(KeyCode.D))
        // {
        //     Destroy(obj);
        // }
        // else if(Input.GetKeyUp(KeyCode.L))
        // {
        //     obj = SceneUIMgr.Instance.LoadSceneUI(SceneUIMgr.SceneUIType.Login);
        // }
    }
}
