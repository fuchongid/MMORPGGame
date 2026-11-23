using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 文本弹出效果：直接传入一个 Text 组件，播放弹出动画
/// 挂到任意 GameObject 上即可（不需要预制体）
/// </summary>
public class TextPopup : MonoBehaviour
{
    [Header("动画参数")]
    public float duration = 1.0f;        // 总时长
    public float startScale = 0.5f;      // 起始缩放
    public float peakScale = 1.2f;       // 弹出峰值缩放
    public float floatSpeed = 60f;       // 上飘速度（像素/秒）
    public float fadeStartRatio = 0.5f;  // 从时长的百分之几开始淡出

    [SerializeField]
    private Text targetText;

    private RectTransform rectTransform;
    private Vector3 baseLocalPos;
    private Color baseColor;
    private float timer;
    private bool playing;

    /// <summary>
    /// 播放弹出效果
    /// </summary>
    /// <param name="text">要控制的 Text 组件</param>
    /// <param name="content">显示的文字内容</param>
    /// <param name="color">文字颜色（不传则保持原色）</param>
    public void Play(string content, Color? color = null)
    {
        if (targetText == null)
        {
            Debug.LogError("TextPopup: Text 组件为空！");
            return;
        }
        //防止没有结束后面又开始跳
        Stop();

        rectTransform = targetText.rectTransform;

        // 记录初始状态
        baseLocalPos = rectTransform.localPosition;
        targetText.text = content;
        targetText.color = color ?? targetText.color;
        baseColor = targetText.color;

        timer = 0f;
        playing = true;

        // 初始缩放
        rectTransform.localScale = Vector3.one * startScale;
    }

    private void Update()
    {
        if (!playing || targetText == null) return;

        timer += Time.deltaTime;
        float progress = timer / duration;

        // 1. 缩放：startScale -> peakScale（前 20%）-> 1（之后）
        float scale;
        if (progress < 0.2f)
        {
            float t = progress / 0.2f;
            scale = Mathf.Lerp(startScale, peakScale, t);
        }
        else
        {
            float t = Mathf.Clamp01((progress - 0.2f) / 0.3f);
            scale = Mathf.Lerp(peakScale, 1f, t);
        }
        rectTransform.localScale = Vector3.one * scale;

        // 2. 上飘
        rectTransform.localPosition = baseLocalPos + Vector3.up * floatSpeed * timer;

        // 3. 淡出
        if (progress > fadeStartRatio)
        {
            float fadeT = (progress - fadeStartRatio) / (1f - fadeStartRatio);
            Color c = baseColor;
            c.a = Mathf.Lerp(1f, 0f, fadeT);
            targetText.color = c;
        }

        // 结束：恢复初始状态并停止
        if (timer >= duration)
        {
            Finish();
        }
    }

    private void Finish()
    {
        playing = false;
        if (targetText != null)
        {
            rectTransform.localScale = Vector3.one;
            rectTransform.localPosition = baseLocalPos;
            Color c = baseColor;
            c.a = 0f;
            targetText.color = c;
        }
    }

    /// <summary>
    /// 强制停止并恢复
    /// </summary>
    public void Stop()
    {
        if (playing) Finish();
    }
}