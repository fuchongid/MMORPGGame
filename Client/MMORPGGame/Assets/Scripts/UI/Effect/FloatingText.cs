using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 飘字组件：负责单个飘字的动画（上飘 + 淡出），使用原生 Text
/// </summary>
public class FloatingText : MonoBehaviour
{
    [Header("动画设置")]
    public float floatSpeed = 1.5f;      // 上飘速度
    public float lifetime = 1.0f;        // 存活时间
    public float fadeStartTime = 0.5f;   // 开始淡出的时间点
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0.5f, 0.2f, 1.2f);

    private Text textComponent;
    private float timer;
    private Color baseColor;

    public void Init(string content, Color color, int fontSize)
    {
        textComponent = GetComponent<Text>();
        textComponent.text = content;
        textComponent.color = color;
        textComponent.fontSize = fontSize;

        baseColor = color;
        timer = 0f;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // 上飘
        transform.localPosition += Vector3.up * floatSpeed * Time.deltaTime;

        // 缩放动画（弹出效果）
        float t = Mathf.Clamp01(timer / 0.2f);
        float scale = scaleCurve.Evaluate(t);
        transform.localScale = Vector3.one * scale;

        // 淡出
        if (timer > fadeStartTime)
        {
            float fadeT = (timer - fadeStartTime) / (lifetime - fadeStartTime);
            Color c = baseColor;
            c.a = Mathf.Lerp(1f, 0f, fadeT);
            textComponent.color = c;
        }

        // 生命周期结束销毁
        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}