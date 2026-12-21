using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UISceneCtrl : Singleton<UISceneCtrl>
{
    /// <summary>
    /// UI类型
    /// </summary>
    public enum SceneUIType
    {
        /// <summary>
        /// 登录
        /// </summary>
        Login,
        /// <summary>
        /// 加载
        /// </summary>
        Loading,
        /// <summary>
        /// 主城
        /// </summary>
        MainCity,


    }

    /// <summary>
    /// 当前场景UI
    /// </summary>
    public UISceneViewBase CurrentUIScene;

    /// <summary>
    /// 加载场景UI
    /// </summary>
    public GameObject LoadSceneUI(SceneUIType uiType)
    {
        GameObject obj = null;
        switch(uiType)
        {
            case SceneUIType.Login:
                //场景ui不需要使用缓存
                obj = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.UIScene, "UI_Root_Login");
                CurrentUIScene = obj.GetComponent<UISceneViewBase>();
            break;
            case SceneUIType.Loading:
            
            break;
            case SceneUIType.MainCity:
                obj = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.UIScene, "UICanvas_City");
                CurrentUIScene = obj.GetComponent<UISceneViewBase>();
                break;
        }

        return obj;
    }
}
