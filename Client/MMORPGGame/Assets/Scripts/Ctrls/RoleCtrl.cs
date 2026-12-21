using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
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
    public float Speed = 10.0f;

    /// <summary>
    /// 出生点
    /// </summary>
    [HideInInspector]
    public Vector3 BornPoint;

    /// <summary>
    /// 视野范围
    /// </summary>
    public float ViewRange;

    /// <summary>
    /// 巡逻范围
    /// </summary>
    public float PatroRange;

    /// <summary>
    /// 攻击范围
    /// </summary>
    public float AttackRange;


    public Animator CurAnimator;

    private RoleHeadBarCtrl roleHeadBarCtrl;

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
    /// 锁定敌人
    /// </summary>
    [HideInInspector]
    public RoleCtrl LockEnemy;

    /// <summary>
    /// 角色受伤委托
    /// </summary>
    public System.Action OnRoleHurt;

    /// <summary>
    /// 角色销毁
    /// </summary>
    public System.Action<RoleCtrl> OnRoleDie;

    /// <summary>
    /// 当前状态机管理器
    /// </summary>
    public RoleFSMMgr CurRoleFSMMgr = null;

    /// <summary>
    /// 更新延迟时间，不能刚初始化就开始更新，
    /// 否则可能会导致DoAI调用CharacterController.Move 的时候位置计算跟物理系统数据不一致，导致位置被重置到原点
    /// 在移动之前调用Physics.SyncTransforms()也可以解决，但是会更消耗性能
    /// </summary>
    private float UpdateDelayTime = 0.0f;

    #endregion

    /// <summary>
    /// 角色初始化方法
    /// </summary>
    public void Init(RoleType roleType, RoleInfoBase roleInfo, IRoleAI ai)
    {
        CurRoleType = roleType;
        CurRoleInfo = roleInfo;
        CurRoleAI = ai;

        SetSInfo();

    }

    private void SetSInfo()
    {
        switch (CurRoleType)
        {
            case RoleType.MainPlayer:
                Speed = 30;
                break;
            case RoleType.Monster:
                Speed = 10;
                break;
            default:
                Speed = 5;
                break;
        }
    }


    void Start()
    {
        CharacterController = GetComponent<CharacterController>();

        if (CurRoleType == RoleType.MainPlayer)
        {
            if (CameraCtrl.Instance != null)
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

        UpdateDelayTime = Time.time + 1.0f;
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

        //延时
        if (Time.time < UpdateDelayTime)
            return;

        //执行AI
        CurRoleAI.DoAI();

        if (CurRoleFSMMgr != null)
            CurRoleFSMMgr.OnUpdate();

        if (CharacterController == null)
            return;


        //摄像机跟随
        if (CurRoleType == RoleType.MainPlayer)
        {
            CameraAutoFollow();
        }

        #region 操作控制

        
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
            roleHeadBarCtrl = m_HeadBar.GetComponent<RoleHeadBarCtrl>();
            roleHeadBarCtrl.Init(m_HeadBarPos, CurRoleInfo.NickName, roleInfo : CurRoleInfo, isShowHpBar: (CurRoleType == RoleType.MainPlayer ? false : true));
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
        if (LockEnemy == null)
            return;

        if(CurRoleFSMMgr.CurRoleCtrl.CurRoleType == RoleType.MainPlayer)
        { 
            Debug.Log("Player To Attack atk");
        }
        
        CurRoleFSMMgr.ChangeState(RoleState.Attack);
        LockEnemy.ToHurt(10, 0.5f);
    }

    /// <summary>
    /// 受伤
    /// </summary>
    /// <param name="attackValue">伤害值</param>
    /// <param name="delay">受伤延迟</param>
    public void ToHurt(int attackValue, float delay)
    {
        StartCoroutine(ToHurtCoroutine(attackValue, delay));
    }

    private IEnumerator ToHurtCoroutine(int attackValue, float delay)
    {
        yield return new WaitForSeconds(delay);

        //Debug.Log("CurHpBefore = " + CurRoleInfo.CurHp);

        //计算得出伤害数值
        int damageValue = attackValue;
        //调用受伤委托
        OnRoleHurt?.Invoke();

        roleHeadBarCtrl.Hurt(damageValue, CurRoleInfo);
        CurRoleInfo.CurHp -= damageValue;

        //Debug.Log("damageValue = " + damageValue);
        //Debug.Log("CurHp = " + CurRoleInfo.CurHp);
        if (CurRoleInfo.CurHp <= 0)
        {
            CurRoleInfo.CurHp = 0;
            CurRoleFSMMgr.ChangeState(RoleState.Die);
        }
        else
        {
            CurRoleFSMMgr.ChangeState(RoleState.Hurt);
        }
    }

    public void ToDie()
    {
        CurRoleFSMMgr.ChangeState(RoleState.Die);
    }
    #endregion

    /// <summary>
    /// 销毁
    /// </summary>
    void OnDestroy()
    {
        if(m_HeadBar != null)
        {
            Destroy(m_HeadBar);
        }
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
            //SetRoleRotationByCamera();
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
