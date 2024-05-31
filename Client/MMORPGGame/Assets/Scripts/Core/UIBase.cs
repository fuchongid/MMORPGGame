/*
 2 * ==============================================================================
 3 *
 4 * Filename: UIBase.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-26 23:39:55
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

/// <summary>
/// UI基类
/// </summary>
public class UIBase : MonoBehaviour
{
    
    void Awake()
    {
        OnAwake();
    }

    void Start()
    {
        addBtnListener();
        OnStart();
    }

    void OnDestroy() 
    {
        BeforeOnDestroy();
    }

    /// <summary>
    /// 添加所有按钮的点击事件
    /// </summary>
    private void addBtnListener()
    {
        Button[] btnArr = GetComponentsInChildren<Button>(true);
        for(int i = 0; i < btnArr.Length; i++)
        {
            //第一种事件添加
            // btnArr[i].onClick.AddListener(OnClick);

            //第二种事件添加
            Button btn =  btnArr[i];
            btn.onClick.AddListener(()=>OnClick(btn));
        }
    }

    //第一种直接获得系统点击对象
    // private void OnClick()
    // {
    //     var button = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
    //     Debug.Log(button.name);
    // }

    //第二种传入点击对象
    private void OnClick(Button btn)
    {
        OnBtnClick(btn);

    }

    

    protected virtual void OnAwake(){}
    protected virtual void OnStart(){}
    protected virtual void BeforeOnDestroy(){}
    protected virtual void OnBtnClick(Button btn){}

}
