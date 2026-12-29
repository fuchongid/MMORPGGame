using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGameServerItemView : MonoBehaviour
{
    /// <summary>
    /// 服务器数据
    /// </summary>
    private RetGameServerEntity m_Entity;
    
    /// <summary>
    /// 服务器状态Icon
    /// </summary>
    [SerializeField]
    private Sprite[] m_GameServerStatus;

    /// <summary>
    /// 当前服务器状态
    /// </summary>
    [SerializeField]
    private Image m_CurGameServerStatus;

    /// <summary>
    /// 名称
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI m_GameServerName;

    public System.Action<RetGameServerEntity> OnGameServerClick;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(GameServerPageClickHandler);
    }

    private void GameServerPageClickHandler()
    {
        OnGameServerClick?.Invoke(m_Entity);
    }

    public void SetUI(RetGameServerEntity entity)
    {
        m_Entity = entity;
        m_GameServerName.text = entity.Name;
        //给Image对象设置图片
        m_CurGameServerStatus.overrideSprite = m_GameServerStatus[entity.RunStatus];

    }
}