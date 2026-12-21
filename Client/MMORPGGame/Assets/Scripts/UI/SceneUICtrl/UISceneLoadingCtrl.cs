
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Loading场景控制器
/// </summary>
public class UISceneLoadingCtrl : UISceneBase
{
    /// <summary>
    /// 进度条
    /// </summary>
    [SerializeField]
    private Slider m_ProgressBar;

    /// <summary>
    /// 进度文本
    /// </summary>
    private Text txtProgress;

    // <summary>
    /// 进度特效
    /// </summary>
    [SerializeField]
    private GameObject m_EffProgress;

    /// <summary>
    /// 特效运动距离
    /// </summary>
    [SerializeField]
    private float effMoveDis = 955;


    protected override void OnAwake()
    {
        base.OnAwake();
        txtProgress = m_ProgressBar.GetComponentInChildren<Text>();
    }

    override protected void OnStart()
    {
        base.OnStart();
    }
    
    /// <summary>
    /// 设置进度条的值
    /// </summary>
    /// <param name="value"></param>
    public void SetProgressValue(float value)
    {
        m_ProgressBar.value = value;

        if(txtProgress == null || m_EffProgress == null || m_ProgressBar == null)
            return;


        float percentValue = 0f;
        string showValue = "";
        if(m_ProgressBar.maxValue == 1)
        {
            percentValue = (int)(value * 100);
        }
        else if(m_ProgressBar.maxValue == 100)
        {
            percentValue = (int)value;
        }
        showValue = percentValue + "%";

        // Debug.Log("value = " + value);
        // Debug.Log("showValue = " + showValue);

        if(txtProgress != null)
        {
            txtProgress.text = showValue;
        }
        if(m_EffProgress != null)
        {
            float px = effMoveDis * percentValue / 100;

            m_EffProgress.transform.localPosition = new Vector3(px, m_EffProgress.transform.localPosition.y, m_EffProgress.transform.localPosition.z);
        }
    }

    /// <summary>
    /// 场景销毁之前将不用的对象引用删除
    /// </summary>
    protected override void BeforeOnDestroy()
    {
        base.BeforeOnDestroy();
        m_EffProgress = null;
        txtProgress = null;
        m_ProgressBar = null;
    }
}
