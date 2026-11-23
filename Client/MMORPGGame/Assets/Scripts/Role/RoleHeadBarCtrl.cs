using UnityEngine;
using UnityEngine.UI;

public class RoleHeadBarCtrl : MonoBehaviour
{
    /// <summary>
    /// 昵称
    /// </summary>
    [SerializeField]
    private Text txtNickName;

    /// <summary>
    /// 昵称
    /// </summary>
    [SerializeField]
    private Text txtJump;

    /// <summary>
    /// 血条
    /// </summary>
    [SerializeField]
    private Slider hpBar;

    /// <summary>
    /// 跳字
    /// </summary>
    [SerializeField]
    private TextPopup textPopup;

    /// <summary>
    /// 对齐的目标点
    /// </summary>
    private Transform m_Target;

    void Start()
    {
        //if(txtNickName == null)
        //{
        //    txtNickName = transform.Find("TxtNickName").GetComponent<Text>();
        //}
    }

    void Update()
    {
        if (m_Target == null)
            return;

        //将3D场景目标点转换成当前视口的目标点
        Vector3 screenPos = Camera.main.WorldToScreenPoint(m_Target.position);

        // 注意：如果物体在相机背后，screenPos.z 会是负数
        //if (screenPos.z < 0) 
        //{
        //    gameObject.SetActive(false); // 或者做其他隐藏处理
        //    return;
        //}
        //gameObject.SetActive(true);

        // 2. 屏幕坐标 -> UI 本地坐标 (Overlay 模式下 cam 参数必须传 null)
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gameObject.transform.parent as RectTransform, // 通常用 Canvas 或父级 RectTransform
            screenPos,
            null, // 关键：Screen Space - Overlay 模式下传 null [citation:3][citation:8]
            out localPoint
        );

        // 3. 赋值给 UI 元素
        //(gameObject.transform as RectTransform).anchoredPosition = localPoint;
        (gameObject.transform as RectTransform).localPosition = localPoint;

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="target"></param>
    /// <param name="nickName"></param>
    /// <param name="isShowHpBar">是否显示血条</param>
    public void Init(Transform target, string nickName, RoleInfoBase roleInfo, bool isShowHpBar = false)
    {
        m_Target = target;
        SetNickName(nickName);
        hpBar.gameObject.SetActive(isShowHpBar);
        setHpBar(roleInfo.CurHp, roleInfo.MaxHp);
    }

    public void SetNickName(string nickName)
    {
        if (txtNickName == null)
            return;

        txtNickName.text = nickName;
    }

    public void Hurt(int damage, RoleInfoBase roleInfo)
    {
        if (damage <= 0 || textPopup == null)
            return;

        textPopup.Play("-" + damage, Color.red);
        setHpBar(roleInfo.CurHp, roleInfo.MaxHp);
    }

    private void setHpBar(int curHp, int maxHp)
    {
        hpBar.maxValue = maxHp;
        hpBar.value = curHp;
    }

}
