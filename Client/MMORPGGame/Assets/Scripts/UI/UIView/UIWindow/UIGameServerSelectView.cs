using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIGameServerSelectView : UIWindowViewBase
{
    /// <summary>
    /// 页签项预设
    /// </summary>
    [SerializeField]
    private GameObject GameServerPageItemPrefab;

    /// <summary>
    /// 页签列表
    /// </summary>
    [SerializeField]
    private GridLayoutGroup GameServerPageGrid;

    /// <summary>
    /// 页签点击委托
    /// </summary>
    public Action<int> OnGameServerPageClick;

    /// <summary>
    /// 服务器项预设
    /// </summary>
    [SerializeField]
    private GameObject GameServerItemPrefab;

    /// <summary>
    /// 服务器列表
    /// </summary>
    [SerializeField]
    private GridLayoutGroup GameServerGrid;

    /// <summary>
    /// 服务器点击委托
    /// </summary>
    public Action<RetGameServerEntity> OnGameServerClick;

    /// <summary>
    /// 服务器列表item对象
    /// </summary>
    private List<GameObject> m_GameServerObjList = new List<GameObject>();


    void Awake()
    {
        for (int i = 0; i < 10; i++)
        {
            GameObject obj = GameObject.Instantiate(GameServerItemPrefab);
            obj.transform.parent = GameServerGrid.transform;
            obj.transform.localScale = Vector3.one;
            obj.transform.localPosition = Vector3.zero;

            m_GameServerObjList.Add(obj);
        }
    }

    /// <summary>
    /// 设置页签列表
    /// </summary>
    /// <param name="lst"></param>
    public void SetGameServerPageUI(List<RetGameServerPageEntity> lst)
    {
        if (GameServerPageItemPrefab == null)
            return;

        if (lst == null || lst.Count == 0)
            return;

        for(int i = 0; i < lst.Count; i++)
        {
            GameObject obj = GameObject.Instantiate(GameServerPageItemPrefab);
            obj.transform.parent = GameServerPageGrid.transform;
            obj.transform.localScale = Vector3.one;
            obj.transform.localPosition = Vector3.zero;


            UIGameServerPageItemView view = obj.GetComponent<UIGameServerPageItemView>();
            if(view != null)
            {
                view.SetUI(lst[i]);
                view.OnGameServerPageClick = OnGameServerPageClick;
            }
        }
    }
    
    ///// <summary>
    ///// 页签点击回调
    ///// </summary>
    ///// <param name="pageIdx"></param>
    //private void OnGameServerPageClick(int pageIdx)
    //{
    //    AppDebug.Log($"您点击了第{pageIdx}页");
    //}

    /// <summary>
    /// 设置服务器列表
    /// </summary>
    /// <param name="lst"></param>
    public void SetGameServerUI(List<RetGameServerEntity> lst)
    {
        if (GameServerItemPrefab == null)
            return;

        if (lst == null || lst.Count == 0)
            return;

        int lastIdx = lst.Count;
        for (int i = 0; i < lst.Count; i++)
        {
            GameObject obj = m_GameServerObjList[i];
            if(!obj.activeSelf)
            {
                obj.SetActive(true);
            }

            UIGameServerItemView view = obj.GetComponent<UIGameServerItemView>();
            if (view != null)
            {
                view.SetUI(lst[i]);
                view.OnGameServerClick = OnGameServerClick;
            }
        }

        if (lastIdx < 10)
        {
            for (int i = lastIdx; i < 10; i++)
            {
                GameObject obj = m_GameServerObjList[i];
                if(obj.activeSelf)
                {
                    obj.SetActive(false);
                }
            }
        }
    }

    #region 已选择的服务器
    /// <summary>
    /// 已选择的服务器view
    /// </summary>
    [SerializeField]
    private UIGameServerItemView m_CurrSelectGameServer;

    /// <summary>
    /// 设置已选择的服务器
    /// </summary>
    /// <param name="entity"></param>
    public void SetSelectGameServerUI(RetGameServerEntity entity)
    {
        if (m_CurrSelectGameServer == null) return;

        m_CurrSelectGameServer.SetUI(entity);

    }

    #endregion
}
