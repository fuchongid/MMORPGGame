using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class RoleHeadBarCtrl : MonoBehaviour
{
    /// <summary>
    /// 昵称
    /// </summary>
    [SerializeField]
    private Text txtNickName;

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
        Vector3 pos = Camera.main.WorldToViewportPoint(m_Target.position);
        

        gameObject.transform.position = pos;
        
    }

    public void Init(Transform target, string nickName)
    {
        m_Target = target;
        SetNickName(nickName);
    }

    public void SetNickName(string nickName)
    {
        if (txtNickName == null)
            return;

        txtNickName.text = nickName;
    }

}
