/*
 2 * ==============================================================================
 3 *
 4 * Filename: CameraCtrl.cs
 5 * Description: 摄像机控制器
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-21 16:48:05
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCtrl : MonoBehaviour
{
    public static CameraCtrl Instance;

    /// <summary>
    /// 控制摄像机的上下
    /// </summary>
    [SerializeField]
    private Transform m_CameraUpAndDown;

    /// <summary>
    /// 摄像机缩放父物体
    /// </summary>
    [SerializeField]
    private Transform m_CameraZoomContainer;

    /// <summary>
    /// 摄像机容器
    /// </summary>
    [SerializeField]
    private Transform m_CameraContainer;
    
    void Awake()
    {
        Instance = this;
    }


    void Start()
    {
    }

    /// <summary>
    /// 初始化设置
    /// </summary>
    public void Init()
    {
        m_CameraUpAndDown.transform.localEulerAngles = new Vector3(Mathf.Clamp(m_CameraUpAndDown.transform.localEulerAngles.x, 30f, 40f), 0, 0);
    }

    /// <summary>
    /// 设置摄像机旋转
    /// </summary>
    /// <param name="type">0=左，1=右</param>
    public void SetCameraRotate(int type)
    {
        transform.Rotate(0, 40 * Time.deltaTime * (type == 0 ? -1 : 1), 0);
    }

    /// <summary>
    /// 设置摄像机上下
    /// </summary>
    /// <param name="type">0=上，1=下</param>
    public void SetCameraUpAndDown(int type)
    {
        m_CameraUpAndDown.transform.Rotate(30 * Time.deltaTime * (type == 0 ? 1 : -1), 0, 0);
        //限制旋转角度防止视角翻转（欧拉角）
        m_CameraUpAndDown.transform.localEulerAngles = new Vector3(Mathf.Clamp(m_CameraUpAndDown.transform.localEulerAngles.x, 30f, 80f), 0, 0);
    }

    /// <summary>
    /// 设置摄像机缩放
    /// </summary>
    /// <param name="type">0=拉进，1=拉远</param>
    public void SetCameraZoom(int type)
    {
        m_CameraContainer.Translate(Vector3.forward * 10 *Time.deltaTime * (type == 1 ? -1 : 1));
        m_CameraContainer.localPosition = new Vector3(0, 0, Mathf.Clamp(m_CameraContainer.localPosition.z, -10f, -2f));
    }

    /// <summary>
    /// 实时看着主角
    /// </summary>
    /// <param name="pos"></param>
    public void AutoLookAt(Vector3 pos)
    {
        m_CameraZoomContainer.LookAt(pos);
    }

    void OnDrawGizmos() 
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 10);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, 8);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 6);
    }
}
