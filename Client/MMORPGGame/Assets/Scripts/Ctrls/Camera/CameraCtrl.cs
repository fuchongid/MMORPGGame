using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Camera 控制器
/// </summary>
public class CameraCtrl : MonoBehaviour
{
    public static CameraCtrl Instance;

    /// <summary>
    /// 缩放方式
    /// </summary>
    public enum ZoomType
    {
        IN,
        OUT
    }

    [SerializeField]
    /// <summary>
    /// camera 上下移动控制
    /// </summary>
    private Transform m_CameraUpAndDown;
    [SerializeField]
    /// <summary>
    /// camera 缩放控制
    /// </summary>
    private Transform m_CameraZoomContainer;
    [SerializeField]
    /// <summary>
    /// camera 摄像机容器
    /// </summary>
    private Transform m_CamerContainer;

    [SerializeField]
    /// <summary>
    /// 摄像机旋转速度
    /// </summary>
    private float rotateSpeed = 60f;

    [SerializeField]
    /// <summary>
    /// 摄像机缩放速度
    /// </summary>
    private float zoomSpeed = 20f;

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// 横向旋转角度
    /// </summary>
    public Quaternion CameraRotation
    {
        get { return transform.rotation; }
    }

    /// <summary>
    /// 初始化，如果上下旋转不在范围内，设置到范围内
    /// </summary>
    public void Init()
    {
        //限定范围（欧拉角）
        m_CameraUpAndDown.transform.localEulerAngles = new Vector3(Mathf.Clamp(m_CameraUpAndDown.transform.localEulerAngles.x, 5f, 40f), 0, 0);
    }

    /// <summary>
    /// 摄像机旋转
    /// </summary>
    public void CameraRotate(Vector2 mouseLook)
    {
        //左右  Vector3.up:围绕y轴旋转
        transform.localRotation = Quaternion.AngleAxis(-mouseLook.x, Vector3.up);
        //上下
        m_CameraUpAndDown.transform.localRotation = Quaternion.AngleAxis(-mouseLook.y, Vector3.right);

    }

    /// <summary>
    /// 摄像机左右旋转
    /// </summary>
    /// <param name="type">0=左， 1 = 右</param>
    public void SetCameraRotate(int type)
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime * (type == 0 ? -1 : 1), 0);
    }

    /// <summary>
    /// 摄像机上下旋转
    /// </summary>
    /// <param name="type">0=上， 1 = 下</param>
    public void SetCameraUpAndDown(int type)
    {
        m_CameraUpAndDown.transform.Rotate(rotateSpeed * Time.deltaTime * (type == 0 ? -1 : 1), 0, 0);
        //限定范围（欧拉角）
        m_CameraUpAndDown.transform.localEulerAngles = new Vector3(Mathf.Clamp(m_CameraUpAndDown.transform.localEulerAngles.x, 5f, 40f), 0, 0);
    }

    /// <summary>
    /// 摄像机缩放
    /// </summary>
    /// <param name="type">0=近， 1 = 远</param>
    public void SetCameraZoom(ZoomType type)
    {
        m_CamerContainer.transform.Translate(Vector3.forward * Time.deltaTime * (type == ZoomType.OUT ? -zoomSpeed : zoomSpeed));
        m_CamerContainer.transform.localPosition = new Vector3(0, 0, Mathf.Clamp(m_CamerContainer.transform.localPosition.z, -7f, -3f));
    }

    /// <summary>
    /// 摄像机始终聚焦主角
    /// </summary>
    /// <param name="pos"></param>
    public void AutoLookAt(Vector3 pos)
    {
        m_CameraZoomContainer.LookAt(pos);
    }

    private void OnDrawGizmos()
    {
        //Gizmos.color = Color.red;
        //Gizmos.DrawWireSphere(transform.position, 15f);

        //Gizmos.color = Color.blue;
        //Gizmos.DrawWireSphere(transform.position, 14f);

        //Gizmos.color = Color.green;
        //Gizmos.DrawWireSphere(transform.position, 13f);

    }

}
