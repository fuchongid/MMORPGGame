using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleCtrl_1 : MonoBehaviour
{
    void Start()
    {
        m_CharacterController = GetComponent<CharacterController>();
    }

    /// <summary>
    /// 角色控制器
    /// </summary>
    private CharacterController m_CharacterController;

    /// <summary>
    /// 目标位置
    /// </summary>
    private Vector3 m_TargetPos;

    /// <summary>
    /// 移动速度
    /// </summary>
    //[SerializeField]
    private float m_Speed = 15.0f;

    /// <summary>
    /// 转身速度
    /// </summary>
    private float m_RotationSpeed = 0.2f;

    /// <summary>
    /// 转身的目标方向
    /// </summary>
    private Quaternion m_TargetQuaternion;
        

    void Update()
    {
        if (m_CharacterController == null)
            return;

        //判断是否在地面，如果不在地面直接设置到地面为止
        if (!m_CharacterController.isGrounded)
        {
            m_CharacterController.Move(transform.position + new Vector3(0, -1000, 0) - transform.position);
            //m_CharacterController.Move(new Vector3(0, -1000, 0));

        }

        //鼠标操作
        if (Input.GetMouseButtonUp(0))
        {
            //Debug.Log("点击屏幕");

            //从摄像机发出射线
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            RaycastHit hitInfo;

            if (Physics.Raycast(ray, out hitInfo))
            {
                if (hitInfo.collider.gameObject.name.Equals("Terrain", System.StringComparison.CurrentCultureIgnoreCase))
                {
                    //接触点
                    //m_TargetPos = hitInfo.point;
                    m_TargetPos = Vector3.zero;
                    m_TargetPos.Set(hitInfo.point.x, hitInfo.point.y , hitInfo.point.z);
                    m_RotationSpeed = 0;
                }
            }
        }
        

        if (m_TargetPos != Vector3.zero)
        {

            Debug.DrawLine(Camera.main.transform.position, m_TargetPos, Color.red);

            float dis = Vector3.Distance(m_TargetPos, transform.position);
            //Debug.Log("距离 = " + dis);

            if (Vector3.Distance(m_TargetPos, transform.position) > 0.1f)
            {
                //确定朝向
                Vector3 direction = m_TargetPos - transform.position;
                //归一化
                direction = direction.normalized;
                direction = direction * Time.deltaTime * m_Speed;
                direction.y = 0;

                //X和Z轴朝向目标点
                //transform.LookAt(new Vector3(m_TargetPos.x, transform.position.y, m_TargetPos.z));
                //转身过程
                if (m_RotationSpeed <= 1)
                {
                    m_RotationSpeed += 2f * Time.deltaTime;
                    //到目标需要旋转的角度
                    m_TargetQuaternion = Quaternion.LookRotation(direction);
                    //计算插值，算出当前帧需要旋转的角度
                    transform.rotation = Quaternion.Lerp(transform.rotation, m_TargetQuaternion, m_RotationSpeed);

                    //if(Quaternion.Angle(m_TargetQuaternion, transform.rotation) < 1f)
                    //{
                    //    m_RotationSpeed = 1f;
                    //    m_RotationOver = true;
                    //}

                    Debug.Log("m_RotationSpeed = " + m_RotationSpeed);

                }

                m_CharacterController.Move(direction * Time.deltaTime * m_Speed);



            }

        }

    }
}
