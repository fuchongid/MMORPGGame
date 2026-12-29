using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// 文本组件
/// </summary>

[ExecuteInEditMode]
public class TextComp : MonoBehaviour
{
    /// <summary>
    /// 模块
    /// </summary>
    [HideInInspector]
    public string Model;

    /// <summary>
    /// Key
    /// </summary>
    [HideInInspector]
    public string Key;

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (string.IsNullOrEmpty(Model) || string.IsNullOrEmpty(Key))
            return;

        TextMeshProUGUI text = GetComponent<TextMeshProUGUI>();

        string txtStr = LanguageDBModel.Instance.GetText(this.Model, this.Key);
        if (!string.IsNullOrEmpty(txtStr))
        {
            text.text = txtStr;
        }

    }
}
