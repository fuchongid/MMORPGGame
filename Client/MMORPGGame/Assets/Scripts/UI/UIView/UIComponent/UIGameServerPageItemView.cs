using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGameServerPageItemView : MonoBehaviour
{
    /// <summary>
    /// 页码
    /// </summary>
    private int m_PageIndex;

    /// <summary>
    /// 名称
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI m_PageName;

    public System.Action<int> OnGameServerPageClick;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(GameServerPageClickHandler);
    }

    private void GameServerPageClickHandler()
    {
        if(OnGameServerPageClick != null)
        {
            OnGameServerPageClick(m_PageIndex);
        }
    }

    public void SetUI(RetGameServerPageEntity entity)
    {
        m_PageIndex = entity.PageIndex;
        m_PageName.text = entity.PageName;

    }
}
