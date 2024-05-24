using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxCtrl_1 : MonoBehaviour
{
    public Action<GameObject> OnHit;

    void Start()
    {
        //m_Collider = GetComponent<BoxCollider>();
    }

    public void Hit()
    {
        if(OnHit != null)
        {
            OnHit(gameObject);
        }
    }

    //private Vector3 m_TargetPos;
    //private float m_Speed = 7.0f;
    //private BoxCollider m_Collider;

    void Update()
    {

        #region  箱子移动
        /**
        if(Input.GetMouseButtonUp(0))
        {
            Debug.Log("点击屏幕");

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
                    m_TargetPos.Set(hitInfo.point.x, hitInfo.point.y + m_Collider.size.y * 0.5f, hitInfo.point.z);


                }
            }
        }

        if (m_TargetPos != Vector3.zero)
        {

            //Debug.DrawLine(Camera.main.transform.position, m_TargetPos, Color.red);

            float dis = Vector3.Distance(m_TargetPos, transform.position);
            Debug.Log("距离 = " + dis);

            if (Vector3.Distance(m_TargetPos, transform.position) > 0.1f)
            {
                //修改朝向
                transform.LookAt(m_TargetPos);
                transform.Translate(Vector3.forward * Time.deltaTime * m_Speed);
            }

        }
        */
        #endregion


    }
}
