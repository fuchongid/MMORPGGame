using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 角色控制器
/// </summary>
public class RoleCtrl : MonoBehaviour
{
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

    public Animator CurAnimator;

    /// <summary>
    /// 角色类型
    /// </summary>
    public RoleType CurRoleType = RoleType.None;

    /// <summary>
    /// 当前角色信息
    /// </summary>
    public RoleInfoBase CurRoleInfo = null;

    /// <summary>
    /// 当前角色AI
    /// </summary>
    public IRoleAI CurRoleAI = null;

    /// <summary>
    /// 当前状态机管理器
    /// </summary>
    public RoleFSMMgr CurRoleFSMMgr = null;

    /// <summary>
    /// 角色初始化方法
    /// </summary>
    public void Init(RoleType roleType, RoleInfoBase roleInfo, IRoleAI ai)
    {
        CurRoleType = roleType;
        CurRoleInfo = roleInfo;
        CurRoleAI = ai;

    }


    void Start()
    {
        m_CharacterController = GetComponent<CharacterController>();
        if(CameraCtrl.Instance != null)
        {
            CameraCtrl.Instance.Init();
        }

        
        //状态机管理器实例化
        CurRoleFSMMgr = new RoleFSMMgr(this);
        ToIdle();

    }

    void Update()
    {
        //角色没有AI
        //if (CurRoleAI == null)
        //    return;
        ////执行AI
        //CurRoleAI.excute();

        if (CurRoleFSMMgr != null)
            CurRoleFSMMgr.OnUpdate();

        if (m_CharacterController == null)
            return;

        //判断是否在地面，如果不在地面直接设置到地面为止
        if (!m_CharacterController.isGrounded)
        {
            //m_CharacterController.Move(transform.position + new Vector3(0, -1000, 0) - transform.position);
            m_CharacterController.Move(new Vector3(0, -1000, 0));

        }
        
        //点击右键拾取道具
        if (Input.GetMouseButtonUp(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            //点击一个
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, 1 << LayerMask.NameToLayer("Item")))
            {
                Debug.Log("找到了：" + hit.collider.gameObject.name);
                BoxCtrl boxCtrl = hit.collider.GetComponent<BoxCtrl>();
                if(boxCtrl != null)
                {
                    boxCtrl.Hit();
                }
                
            }

            //点击多个
            //RaycastHit[] hitArr = Physics.RaycastAll(ray, Mathf.Infinity, 1 << LayerMask.NameToLayer("Item"));
            //if (hitArr.Length > 0)
            //{
            //    for (int i = 0; i < hitArr.Length; i++)
            //    {
            //        Debug.Log("找到了：" + hitArr[i].collider.gameObject.name);
            //    }
            //}

            //球形范围检测
            //Collider[] collliders = Physics.OverlapSphere(transform.position, 3, 1 << LayerMask.NameToLayer("Item"));
            //if (collliders.Length > 0)
            //{
            //    for (int i = 0; i < collliders.Length; i++)
            //    {
            //        Collider collider = collliders[i];
            //        Debug.Log("找到了：" + collider.gameObject.name);
            //    }
            //}

        }

        OnPlayerClickGround();
        CameraAutoFollow();

        if(Input.GetKeyUp(KeyCode.R))
        {
            //Debug.Log("Press R");
            ToRun();
        }
        else if(Input.GetKeyUp(KeyCode.N))
        {
            //Debug.Log("Press N");
            ToIdle();
        }
        else if (Input.GetKeyUp(KeyCode.A))
        {
            ToAttack();
        }
        else if (Input.GetKeyUp(KeyCode.H))
        {
            ToHurt();
        }
        else if (Input.GetKeyUp(KeyCode.D))
        {
            ToDie();
        }

        //动画控制
        //animatorCtrl();
    }

    #region 角色控制方法
    public void ToIdle()
    {
        CurRoleFSMMgr.ChangeState(RoleState.Idle);
    }

    public void ToRun()
    {
        CurRoleFSMMgr.ChangeState(RoleState.Run);
    }

    public void ToAttack()
    {
        CurRoleFSMMgr.ChangeState(RoleState.Attack);
    }

    public void ToHurt()
    {
        CurRoleFSMMgr.ChangeState(RoleState.Hurt);
    }

    public void ToDie()
    {
        CurRoleFSMMgr.ChangeState(RoleState.Die);
    }
    #endregion

    /**
    private void Reset()
    {
        m_Animator.SetBool("ToRun", false);
        m_Animator.SetBool("ToIdleNormal", false);
        m_Animator.SetInteger("ToPhysicalAtk", 0);
        m_Animator.SetBool("ToHurt", false);
        m_Animator.SetBool("ToDie", false);
        m_Animator.SetBool("ToIdleFight", false);
    }

    //动画播放
    private void animatorCtrl()
    {

        if (!m_Animator)
        {
            return;
        }

        AnimatorStateInfo info = m_Animator.GetCurrentAnimatorStateInfo(0);

        if (info.IsName("Idel_Normal"))
        {
            m_Animator.SetInteger("CurState", 1);
        }
        else if (info.IsName("Idle_Fight"))
        {
            m_Animator.SetInteger("CurState", 2);
        }
        else if (info.IsName("Run"))
        {
            m_Animator.SetInteger("CurState", 3);
        }
        else if (info.IsName("Hurt"))
        {
            m_Animator.SetInteger("CurState", 4);
        }
        else if (info.IsName("Die"))
        {
            m_Animator.SetInteger("CurState", 5);
        }
        else if (info.IsName("PhyAttack1"))
        {
            m_Animator.SetInteger("CurState", 6);
            if (info.normalizedTime >= 1.0f)
            {
                Reset();
                m_Animator.SetBool("ToIdleNormal", true);
            }
        }

        int curState = m_Animator.GetInteger("curState");



        if (Input.GetKeyUp(KeyCode.R))
        {
            Reset();
            m_Animator.SetBool("ToRun", true);
        }
        else if (Input.GetKeyUp(KeyCode.N))
        {
            Reset();
            m_Animator.SetBool("ToIdleNormal", true);
        }
        else if (Input.GetKeyUp(KeyCode.A))
        {
            Reset();
            m_Animator.SetInteger("ToPhysicalAtk", 1);
        }


    }

    */

    /// <summary>
    /// 点击地面
    /// </summary>
    private void OnPlayerClickGround()
    {
        //判断点击到ui对象了
        if (EventSystem.current.IsPointerOverGameObject())
        {
            //点击ui对象
            //Debug.Log("点击到UI");
            return;
        }

        #region 点击屏幕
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
                    m_TargetPos.Set(hitInfo.point.x, hitInfo.point.y, hitInfo.point.z);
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

                    //Debug.Log("m_RotationSpeed = " + m_RotationSpeed);

                }

                m_CharacterController.Move(direction * Time.deltaTime * m_Speed);

            }

        }
        #endregion
    }

    //摄像机自动跟随主角
    private void CameraAutoFollow()
    {
        if (CameraCtrl.Instance == null)
            return;

        CameraCtrl.Instance.transform.position = transform.position;

        //CameraCtrl.Instance.AutoLookAt(gameObject.transform.position);


        //操作
        //if (Input.GetKey(KeyCode.A))
        //{
        //    CameraCtrl.Instance.SetCameraRotate(0);
        //}
        //else if (Input.GetKey(KeyCode.D))
        //{
        //    CameraCtrl.Instance.SetCameraRotate(1);
        //}

        //if (Input.GetKey(KeyCode.S))
        //{
        //    CameraCtrl.Instance.SetCameraUpAndDown(0);
        //}
        //else if (Input.GetKey(KeyCode.W))
        //{
        //    CameraCtrl.Instance.SetCameraUpAndDown(1);
        //}

        //if (Input.GetKey(KeyCode.I))
        //{
        //    CameraCtrl.Instance.SetCameraZoom(CameraCtrl.ZoomType.IN);
        //}
        //else if (Input.GetKey(KeyCode.O))
        //{
        //    CameraCtrl.Instance.SetCameraZoom(CameraCtrl.ZoomType.OUT);
        //}


    }

    private void OnDrawGizmos()
    {
        //Gizmos.color = Color.red;
        //Gizmos.DrawWireSphere(transform.position, 3);
    }

}
