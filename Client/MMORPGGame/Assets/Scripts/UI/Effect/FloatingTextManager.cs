using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 飘字管理器：负责生成飘字，使用原生 Text
/// </summary>
public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance { get; private set; }

    [Header("预制体")]
    [Tooltip("需要挂 FloatingText 组件，并且是 UnityEngine.UI.Text")]
    public FloatingText floatingTextPrefab;

    [Header("默认设置")]
    public int defaultFontSize = 40;
    public Color damageColor = Color.red;
    public Color healColor = Color.green;
    public Color critColor = new Color(1f, 0.6f, 0f); // 暴击橙色

    [Header("位置随机偏移")]
    public float randomOffsetX = 30f;
    public float randomOffsetY = 20f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// 显示飘字
    /// </summary>
    /// <param name="content">显示内容，如 "-100"</param>
    /// <param name="worldPos">世界坐标位置</param>
    /// <param name="color">文字颜色</param>
    /// <param name="fontSize">字体大小，<=0 则使用默认</param>
    /// <param name="parent">父节点，通常传入 Canvas 或其子节点</param>
    public void Show(string content, Vector3 worldPos, Color? color = null, int fontSize = -1, Transform parent = null)
    {
        if (floatingTextPrefab == null)
        {
            Debug.LogError("FloatingText prefab 未设置！");
            return;
        }

        if (parent == null) parent = transform;

        FloatingText ft = Instantiate(floatingTextPrefab, parent);

        Canvas canvas = parent.GetComponentInParent<Canvas>();
        Camera uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        // 世界坐标 -> 屏幕坐标
        Vector3 screenPos3 = uiCam == null
            ? Camera.main.WorldToScreenPoint(worldPos)
            : uiCam.WorldToScreenPoint(worldPos);
        Vector2 screenPos = new Vector2(screenPos3.x, screenPos3.y);

        // 屏幕坐标 -> UI 本地坐标
        RectTransform canvasRect = parent as RectTransform;
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, uiCam, out localPos);

        localPos.x += Random.Range(-randomOffsetX, randomOffsetX);
        localPos.y += Random.Range(-randomOffsetY, randomOffsetY);

        ft.transform.localPosition = localPos;

        Color useColor = color ?? damageColor;
        int useSize = fontSize > 0 ? fontSize : defaultFontSize;
        ft.Init(content, useColor, useSize);
    }

    // ---- 快捷调用示例 ----

    /// <summary>显示伤害数字（默认红色）</summary>
    public void ShowDamage(float damage, Vector3 worldPos)
    {
        Show($"-{Mathf.RoundToInt(damage)}", worldPos, damageColor);
    }

    /// <summary>显示暴击伤害（橙色，更大字号）</summary>
    public void ShowCrit(float damage, Vector3 worldPos)
    {
        Show($"-{Mathf.RoundToInt(damage)}!", worldPos, critColor, Mathf.RoundToInt(defaultFontSize * 1.5f));
    }

    /// <summary>显示治疗（绿色，带 +）</summary>
    public void ShowHeal(float amount, Vector3 worldPos)
    {
        Show($"+{Mathf.RoundToInt(amount)}", worldPos, healColor);
    }
}