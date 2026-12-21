using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginSceneCtrl : MonoBehaviour
{

    GameObject obj;
    void Awake() 
    {
        //obj = SceneUIMgr.Instance.LoadSceneUI(SceneUIMgr.SceneUIType.Login);
        UISceneCtrl.Instance.LoadSceneUI(UISceneCtrl.SceneUIType.Login);
    }

    void Start()
    {
        
    }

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
