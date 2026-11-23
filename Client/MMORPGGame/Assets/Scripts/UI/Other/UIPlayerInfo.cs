using System;
using UnityEngine;
using UnityEngine.UI;

public class UIPlayerInfo : MonoBehaviour
{
    /// <summary>
    /// 名称
    /// </summary>
    [SerializeField]
    private Text txtNickName;

    /// <summary>
    /// 等级
    /// </summary>
    [SerializeField]
    private Text txtLevel;

    /// <summary>
    /// 血条
    /// </summary>
    [SerializeField]
    private Image HpBar;

    /// <summary>
    /// 能量条
    /// </summary>
    [SerializeField]
    private Image MpBar;

    public static UIPlayerInfo Instance;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if(GlobalInit.Instance.CurPlayer != null)
        {
            GlobalInit.Instance.CurPlayer.OnRoleHurt = MainPlayerHurt;
        }
    }

    private void MainPlayerHurt()
    {
        HpBar.fillAmount = (float)GlobalInit.Instance.CurPlayer.CurRoleInfo.CurHp / GlobalInit.Instance.CurPlayer.CurRoleInfo.MaxHp;
    }

    public void SetPlayerInfo()
    {
        txtNickName.text = GlobalInit.Instance.CurPlayer.CurRoleInfo.NickName;
        MainPlayerHurt();
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
