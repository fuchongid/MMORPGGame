/*
 2 * ==============================================================================
 3 *
 4 * Filename: RoleCtrl.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-19 14:23:05
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DigitalRubyShared;

public class RoleCtrl : MonoBehaviour
{
    private Vector3 m_TargetPos = Vector3.zero;
    private CharacterController m_CharacterController;
    [SerializeField]
    private float m_Speed = 10f;
    /// <summary>
    /// 转身速度
    /// </summary>
    private float m_RotationSpeed = 0.2f;
    private Quaternion m_TargetQuaternion;

    private void DebugText(string text, params object[] format)
    {
        //bottomLabel.text = string.Format(text, format);
        Debug.Log(string.Format(text, format));
    }

    void Start()
    {
        m_CharacterController = GetComponent<CharacterController>();
        if(CameraCtrl.Instance != null)
        {
            CameraCtrl.Instance.Init();
        }

        //创建手势识别对象
        //CreateTapGesture();         //单击
        //CreateLongPressGesture();   //长按滑动
        // CreateScaleGesture();       //缩放
    }

    void Update()
    {
        if(!m_CharacterController)
            return;

            //主角接地
        if(!m_CharacterController.isGrounded)
        {
            m_CharacterController.Move((transform.position + new Vector3(0, -1000, 0)) - transform.position);
        }

        
        //线段射线检测
        if(Input.GetMouseButtonUp(1))
        {
            // Debug.Log("mouse button up 1");

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            // // 检测单个物体
            RaycastHit hit;
            if(Physics.Raycast(ray, out hit, Mathf.Infinity, 1 << LayerMask.NameToLayer("Item")))
            {
                //获取箱子的控制器脚本
                BoxCtrl boxCtrl = hit.collider.GetComponent<BoxCtrl>();
                if(boxCtrl != null)
                {
                    boxCtrl.Hit();
                }
                // Debug.Log("找到了" + hit.collider.gameObject.name);
            }

            // if(Physics.Raycast(ray, out hit))
            // {
            //     Debug.Log("找到了" + hit.collider.gameObject.name);
            // }
            
            //检测多个物体（视角重叠的都可以投射到）
            // RaycastHit[] hitArr = Physics.RaycastAll(ray, Mathf.Infinity, 1 << LayerMask.NameToLayer("Item"));
            // if(hitArr != null && hitArr.Length > 0)
            // {
            //     for(int i = 0; i < hitArr.Length; i++)
            //     {
            //         Debug.Log("找到了:" + hitArr[i].collider.gameObject.name);
            //     }
            // }

            
            
        }
        

        /**
        //球形射线检测
        if(Input.GetMouseButtonUp(1))
        {
            Collider[] colliderArr = Physics.OverlapSphere(transform.position, 3, 1<<LayerMask.NameToLayer("Item"));
            if(colliderArr != null && colliderArr.Length > 0)
            {
                for(int i = 0; i < colliderArr.Length; i++)
                {
                    Debug.Log("找到了:" + colliderArr[i].gameObject.name);
                }
            }
        }

        */


        #region 主角移动
        
        //点击屏幕(鼠标抬起左键（0），或者移动设备上触摸1次)
        // if(Input.GetMouseButtonUp(0))
        // {
        //     // Debug.Log("点击屏幕");
        //     SetRoleMoveTarget();
        // }

        
                
        //如果目标点不算原点
        if(m_TargetPos != Vector3.zero)
        {
            // Debug.DrawLine(Camera.main.transform.position, m_TargetPos);
            if(Vector3.Distance(m_TargetPos, transform.position) > 0.4f)
            {
                // transform.LookAt(m_TargetPos);
                // transform.Translate(Vector3.forward * Time.deltaTime * m_Speed, Space.Self);

                Vector3 direction = m_TargetPos - transform.position;
                //归一化(xyz三个方向值都为1,保证所有方向速度一致)
                direction = direction.normalized;
                direction = direction * Time.deltaTime * m_Speed;
                direction.y = 0;
                //转身（防止角色趴下或者躺下，因为点击的地面位置Y值可能比角色高或者低）
                // transform.LookAt(new Vector3(m_TargetPos.x, transform.position.y, m_TargetPos.z));
                //让角色缓慢转身
                if(m_RotationSpeed <= 1)
                {
                    m_RotationSpeed+=3f * Time.deltaTime;
                    m_TargetQuaternion = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Lerp(transform.rotation, m_TargetQuaternion, m_RotationSpeed);
                    if(Quaternion.Angle(m_TargetQuaternion, transform.rotation) < 1f)
                    {
                        m_RotationSpeed = 1;
                    }
                }

                m_CharacterController.Move(direction);

            }
        }
        #endregion
        //自动跟随
        CameraAutoFollow();

        //视角缩放
        #if UNITY_EDITOR || UNITY_STANDALONE_WIN
            //pc平台
            if(Input.GetAxis("Mouse ScrollWheel") < 0)
            {
                CameraCtrl.Instance.SetCameraZoom(0);
            }
            else if(Input.GetAxis("Mouse ScrollWheel") > 0)
            {
                CameraCtrl.Instance.SetCameraZoom(1);
            }
        #elif UNITY_ANDROID || UNITY_IPHONE
            if(Input.touchCount > 1)
            {
                if(Input.GetTouch(0).phase == UnityEngine.TouchPhase.Moved || Input.GetTouch(1).phase == UnityEngine.TouchPhase.Moved)
                {
                    m_TempFinger1Pos = Input.GetTouch(0).position;
                    m_TempFinger2Pos = Input.GetTouch(1).position;
                    if(Vector2.Distance(m_OldFinger1Pos, m_OldFinger2Pos) < Vector2.Distance(m_TempFinger1Pos, m_TempFinger2Pos))
                    {
                        //放大
                        CameraCtrl.Instance.SetCameraZoom(0);
                    }
                    else
                    {
                        //缩小
                        CameraCtrl.Instance.SetCameraZoom(1);
                    }

                    m_OldFinger1Pos = m_TempFinger1Pos; 
                    m_OldFinger2Pos = m_TempFinger2Pos;

                }
            }
        #endif
            
        
        
    }

    /// <summary>
    /// 设置角色移动的目标点
    /// </summary>
    private void SetRoleMoveTarget()
    {
        //摄像机发射射线
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;
        if(Physics.Raycast(ray, out hitInfo))
        {
            if(hitInfo.collider.gameObject.name.Equals("Ground", System.StringComparison.OrdinalIgnoreCase))
            {
                //取到目标点
                m_TargetPos = hitInfo.point;
                m_RotationSpeed = 0;
            }
        }

    }
    
    /// <summary>
    /// 摄像机自动跟随
    /// </summary>
    private void CameraAutoFollow()
    {
        if(CameraCtrl.Instance == null)
            return;

        CameraCtrl.Instance.transform.position = gameObject.transform.position;
        // CameraCtrl.Instance.AutoLookAt(gameObject.transform.position);

        // if(Input.GetKey(KeyCode.A))
        // {
        //     CameraCtrl.Instance.SetCameraRotate(0);
        // }
        // else if(Input.GetKey(KeyCode.D))
        // {
        //     CameraCtrl.Instance.SetCameraRotate(1);
        // }
        // else if(Input.GetKey(KeyCode.W))
        // {
        //     CameraCtrl.Instance.SetCameraUpAndDown(0);
        // }
        // else if(Input.GetKey(KeyCode.S))
        // {
        //     CameraCtrl.Instance.SetCameraUpAndDown(1);
        // }
        // else if(Input.GetKey(KeyCode.I))
        // {
        //     CameraCtrl.Instance.SetCameraZoom(0);
        // }
        // else if(Input.GetKey(KeyCode.L))
        // {
        //     CameraCtrl.Instance.SetCameraZoom(1);
        // }
    }
    
    //----------------------------------------- 手势控制    --------------------------------------------
    /// <summary>
    /// 手势控制的方向
    /// </summary>
    private enum FingerDir
    {
        Left,
        Right,
        Up,
        Down
    }


    private Vector2 m_TempFinger1Pos;
    private Vector2 m_TempFinger2Pos;
    private Vector2 m_OldFinger1Pos;
    private Vector2 m_OldFinger2Pos;

    /// <summary>
    /// 手指上一次的位置
    /// </summary>
    private Vector2 m_OldFingerPos;
    /// <summary>
    /// 手指滑动方向
    /// </summary>
    private Vector2 m_Dir;
    /// <summary>
    /// 上次的缩放系数
    /// </summary>
    // private float m_OldScaleMultiplier = 1.0f;


    /// <summary>
    /// 单击手势识别器对象
    /// </summary>
    private TapGestureRecognizer tapGesture;
    /// <summary>
    /// 双击手势识别器对象
    /// </summary>
    // private TapGestureRecognizer doubleTapGesture;
    /// <summary>
    /// 长按手势对象
    /// </summary>
    private LongPressGestureRecognizer longPressGesture;
    /// <summary>
    /// 缩放手势识别器对象
    /// </summary>
    // private ScaleGestureRecognizer scaleGesture;
    

    /// <summary>
    /// 创建单击手势识别器
    /// </summary>
    //private void CreateTapGesture()
    //{
    //    tapGesture = new TapGestureRecognizer();
    //    tapGesture.StateUpdated += TapGestureCallback;
    //    //当检测到有两根手指的时候单手势失效
    //    // tapGesture.RequireGestureRecognizerToFail = doubleTapGesture;
    //    FingersScript.Instance.AddGesture(tapGesture);

    //}

    //private void TapGestureCallback(GestureRecognizer gesture)
    //{
    //    // Debug.Log("手势状态：" + gesture.State);
    //    // if (gesture.State == GestureRecognizerState.Ended)
    //    // {
    //    //      DebugText("Tapped at {0}, {1}", gesture.FocusX, gesture.FocusY);
    //    // }

    //    if (gesture.State == GestureRecognizerState.Ended)
    //    {
    //        SetRoleMoveTarget();
    //    }

    //}


    //private void LongPressGestureCallback(GestureRecognizer gesture)
    //{
    //    if (gesture.State == GestureRecognizerState.Began)
    //    {
    //        DebugText("长按开始: {0}, {1}", gesture.FocusX, gesture.FocusY);
    //        BeginDrag(gesture.FocusX, gesture.FocusY);
    //    }
    //    else if (gesture.State == GestureRecognizerState.Executing)
    //    {
    //        DebugText("长按移动: {0}, {1}", gesture.FocusX, gesture.FocusY);
    //        DragTo(gesture.FocusX, gesture.FocusY);
    //    }
    //    else if (gesture.State == GestureRecognizerState.Ended)
    //    {
    //        DebugText("长按结束: {0}, {1}, delta: {2}, {3}", gesture.FocusX, gesture.FocusY, gesture.DeltaX, gesture.DeltaY);
    //        EndDrag(longPressGesture.VelocityX, longPressGesture.VelocityY);
    //    }
    //}

    /// <summary>
    /// 长按手势识别器(拖拽)
    /// </summary>
    //private void CreateLongPressGesture()
    //{
    //    longPressGesture = new LongPressGestureRecognizer();
    //    longPressGesture.MaximumNumberOfTouchesToTrack = 1;
    //    //按住到可以移动间隔时间
    //    longPressGesture.MinimumDurationSeconds = 0.1f;
    //    longPressGesture.StateUpdated += LongPressGestureCallback;
    //    FingersScript.Instance.AddGesture(longPressGesture);
    //}

    private void BeginDrag(float screenX, float screenY)
    {
        m_OldFingerPos = new Vector2(screenX, screenY);

        // Vector3 pos = new Vector3(screenX, screenY, 0.0f);
        // pos = Camera.main.ScreenToWorldPoint(pos);
        // RaycastHit2D hit = Physics2D.CircleCast(pos, 10.0f, Vector2.zero);
        // if (hit.transform != null && hit.transform.gameObject.name == "Asteroid")
        // {
        //     draggingAsteroid = hit.transform.gameObject;
        //     draggingAsteroid.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        //     draggingAsteroid.GetComponent<Rigidbody2D>().angularVelocity = 0.0f;
        // }
        // else
        // {
        //     longPressGesture.Reset();
        // }
    }

    private void DragTo(float screenX, float screenY)
    {
        Vector2 fingerPos = new Vector2(screenX, screenY);
        m_Dir = fingerPos - m_OldFingerPos;
        // m_OldFingerPos.Set(m_Dir.x, m_Dir.y);
        Debug.Log("m_Dir.x = " + m_Dir.x + ", mDir.y = " + m_Dir.y);

        if(m_Dir.y < m_Dir.x && m_Dir.y > -m_Dir.x)
        {
            //向左
            Debug.Log("向左");
            CameraCtrl.Instance.SetCameraRotate(0);
        }
        else if(m_Dir.y > m_Dir.x && m_Dir.y < -m_Dir.x)
        {
            //向右
            Debug.Log("向右");
            CameraCtrl.Instance.SetCameraRotate(1);
        }
        else if(m_Dir.y > m_Dir.x && m_Dir.y > -m_Dir.x)
        {
            //向上
            Debug.Log("向上");
            CameraCtrl.Instance.SetCameraUpAndDown(0);
        }
        else
        {
            //向下
            Debug.Log("向下");
            CameraCtrl.Instance.SetCameraUpAndDown(1);
        }
        
    }

    private void EndDrag(float velocityXScreen, float velocityYScreen)
    {
        
    }

    // /// <summary>
    // /// 缩放手势识别器
    // /// </summary>
    // private void CreateScaleGesture()
    // {
    //     scaleGesture = new ScaleGestureRecognizer();
    //     scaleGesture.StateUpdated += ScaleGestureCallback;
    //     FingersScript.Instance.AddGesture(scaleGesture);
    // }
    
    // private void ScaleGestureCallback(GestureRecognizer gesture)
    // {
    //     if (gesture.State == GestureRecognizerState.Executing)
    //     {
    //         // Debug.Log("ScaleMultiplier = " + scaleGesture.ScaleMultiplier);

    //         Debug.Log("scaleGesture.ScaleMultiplier : " + scaleGesture.ScaleMultiplier);
    //         if(m_OldScaleMultiplier > scaleGesture.ScaleMultiplier)
    //         {
    //             CameraCtrl.Instance.SetCameraZoom(0);
    //             Debug.Log("scale 0");
    //         }
    //         else
    //         {
    //             CameraCtrl.Instance.SetCameraZoom(1);
    //             Debug.Log("scale 1");
    //         }

    //         m_OldScaleMultiplier = scaleGesture.ScaleMultiplier;
    //     }
    // }

   

    // private void OnDrawGizmos() 
    // {
    //     Gizmos.color = Color.red;
    //     Gizmos.DrawWireSphere(transform.position, 3f);
    // }

    
}
