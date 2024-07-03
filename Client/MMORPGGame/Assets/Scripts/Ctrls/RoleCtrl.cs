using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 角色控制器
/// </summary>
public class RoleCtrl : MonoBehaviour
{
    #region 成员变量或属性
    /// <summary>
    /// 昵称挂点
    /// </summary>
    [SerializeField]
    private Transform m_HeadBarPos;

    /// <summary>
    /// Title 血条
    /// </summary>
    private GameObject m_HeadBar;

    /// <summary>
    /// 角色控制器
    /// </summary>
    [HideInInspector]
    public CharacterController CharacterController;

    /// <summary>
    /// 目标位置
    /// </summary>
    [HideInInspector]
    public Vector3 TargetPos = Vector3.zero;

    /// <summary>
    /// 移动速度
    /// </summary>
    [HideInInspector]
    public float Speed = 15.0f;

    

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

    #endregion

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
        CharacterController = GetComponent<CharacterController>();

        if(CurRoleType == RoleType.MainPlayer)
        {
            if(CameraCtrl.Instance != null)
            {
                CameraCtrl.Instance.Init();
            }
        }

        
        //状态机管理器实例化
        CurRoleFSMMgr = new RoleFSMMgr(this);
        ToIdle();
        InitHeadBar();

        StartCoroutine(SetRoleOnGround());
        SetRoleRotationByCamera();
    }

    /// <summary>
    /// 接地
    /// </summary>
    IEnumerator SetRoleOnGround()
    {
        yield return new WaitForFixedUpdate();
        //判断是否在地面，如果不在地面直接设置到地面为止
        if (CharacterController && !CharacterController.isGrounded)
        {
            //CharacterController.Move(transform.position + new Vector3(0, -1000, 0) - transform.position);
            CharacterController.Move(new Vector3(0, -1000, 0));

        }
        yield return null;
    }

    #region Update

    void Update()
    {
        //角色没有AI
        if (CurRoleAI == null)
            return;
        //执行AI
        CurRoleAI.excute();

        if (CurRoleFSMMgr != null)
            CurRoleFSMMgr.OnUpdate();

        if (CharacterController == null)
            return;


        //摄像机跟随
        if(CurRoleType == RoleType.MainPlayer)
        {
            CameraAutoFollow();
        }

        #region 操作控制

        OnPlayerClickGround();
        /**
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
        */
        #endregion
    }
    #endregion

    /// <summary>
    /// 角色头顶Title
    /// </summary>
    private void InitHeadBar()
    {
        //加载Title资源
        m_HeadBar = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.UIComponent, "RoleHeadBar");
        if (m_HeadBar != null)
        {
            if (RoleHeadBarRoot.Instance == null) return;

            if (CurRoleInfo == null) return;

            if (m_HeadBarPos == null) return;

            m_HeadBar.transform.SetParent(RoleHeadBarRoot.Instance.gameObject.transform, false);
            m_HeadBar.transform.localScale = Vector3.one;
            RoleHeadBarCtrl roleHeadBarCtrl = m_HeadBar.GetComponent<RoleHeadBarCtrl>();
            roleHeadBarCtrl.Init(m_HeadBarPos, CurRoleInfo.NickName);


        }


    }

    #region 角色控制方法
    public void ToIdle()
    {
        CurRoleFSMMgr.ChangeState(RoleState.Idle);
    }

    public void MoveTo(Vector3 targetPos)
    {
        //Debug.Log("RoleCtrl Move To TargetPos = " + targetPos);
        if (targetPos == Vector3.zero)
        {
            return;
        }
        //Debug.DrawLine(Camera.main.transform.position, TargetPos, Color.red);
        TargetPos = targetPos;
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
        //if (Input.GetMouseButtonUp(0))
        //{
        //    //Debug.Log("点击屏幕");

        //    //从摄像机发出射线
        //    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        //    RaycastHit hitInfo;
            
        //    if (Physics.Raycast(ray, out hitInfo))
        //    {
        //        if (hitInfo.collider.gameObject.name.Equals("Terrain", System.StringComparison.CurrentCultureIgnoreCase))
        //        {
        //            //接触点
        //            //TargetPos = Vector3.zero;
        //            //TargetPos.Set(hitInfo.point.x, hitInfo.point.y, hitInfo.point.z);
        //            //m_RotationSpeed = 0;


        //            if(GlobalInit.Instance.CurPlayer != null)
        //            {
        //                GlobalInit.Instance.CurPlayer.MoveTo(hitInfo.point);
        //            }
        //        }
        //    }
        //}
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

        //操作
        float axisH = Input.GetAxis("Horizontal");
        if (axisH < 0)
        {
            //向左转
            CameraCtrl.Instance.SetCameraRotate(0);
            //角色旋转
            SetRoleRotationByCamera();


        }
        else if (axisH > 0)
        {
            //向右转
            CameraCtrl.Instance.SetCameraRotate(1);
            //角色旋转
            SetRoleRotationByCamera();
        }


    }

    //角色朝向背对着摄像机
    private void SetRoleRotationByCamera()
    {
        Quaternion quat = CameraCtrl.Instance.CameraRotation;
        transform.rotation = quat;
    }


    private void OnDrawGizmos()
    {
        //Gizmos.color = Color.red;
        //Gizmos.DrawWireSphere(transform.position, 3);
    }

}
