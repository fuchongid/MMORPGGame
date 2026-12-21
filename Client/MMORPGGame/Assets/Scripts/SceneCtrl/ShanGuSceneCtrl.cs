using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShanGuSceneCtrl : MonoBehaviour
{
    

    void Start()
    {

        #region 测试时，如果不是从登录界面进来的会缺少一些场景对象，在这里添加一下
        //给当前玩家赋值
        //Debug.Log("GameObject.name = " + obj.name);

        //场景如果没有添加GlobalInit，表示不是从登录进来的，所有要新创建一个全局初始化对象
        if (GlobalInit.Instance == null)
        {
            GameObject globalObj = GameObject.Find("GlobalInit");
            if (globalObj == null)
            {
                globalObj = new GameObject("GlobalInit");  // 场景里没有就新建一个
            }
            globalObj.AddComponent<GlobalInit>();
            GlobalInit.Instance.CurRoleNickName = "小花";
        }
        #endregion

        //加载完毕
        if (DelegateDefine.Instance.OnSceneLoadCompleted != null)
        {
            DelegateDefine.Instance.OnSceneLoadCompleted.Invoke();
        }


    }

    void Update()
    {
        
    }
}
