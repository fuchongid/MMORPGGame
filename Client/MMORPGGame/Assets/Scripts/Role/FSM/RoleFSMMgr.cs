using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 角色状态机管理器
/// (角色控制器通过状态机管理器控制状态)
/// </summary>
public class RoleFSMMgr
{
    /// <summary>
    /// 当前角色控制器
    /// </summary>
    public RoleCtrl CurRoleCtrl { get; private set; }

    /// <summary>
    /// 当前角色状态枚举
    /// </summary>
    public RoleState CurRoleStateEnum { get; private set; }

    /// <summary>
    /// 当前角色状态
    /// </summary>
    private RoleStateAbstract m_CurRoleState = null;


    public Dictionary<RoleState, RoleStateAbstract> m_RoleStateDic;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="roleCtrl"></param>
    public RoleFSMMgr(RoleCtrl roleCtrl) 
    {
        CurRoleCtrl = roleCtrl;
        m_RoleStateDic = new Dictionary<RoleState, RoleStateAbstract>();

        //初始化所有状态
        m_RoleStateDic[RoleState.Idle] = new RoleStateIdle(this);
        m_RoleStateDic[RoleState.Run] = new RoleStateRun(this);
        m_RoleStateDic[RoleState.Attack] = new RoleStateAttack(this);
        m_RoleStateDic[RoleState.Hurt] = new RoleStateHurt(this);
        m_RoleStateDic[RoleState.Die] = new RoleStateDie(this);

        if(m_RoleStateDic.ContainsKey(CurRoleStateEnum))
        {
            m_CurRoleState = m_RoleStateDic[CurRoleStateEnum];
        }
        

    }

    /// <summary>
    /// 每帧执行
    /// </summary>
    public void OnUpdate()
    {
        if(m_CurRoleState  != null)
        {
            m_CurRoleState.OnUpdate();
        }

        //Debug.Log("ChangeState m_CurRoleState = " + m_CurRoleState);
    }

    /// <summary>
    /// 切换状态
    /// </summary>
    /// <param name="state"></param>
    public void ChangeState(RoleState state)
    {
        //Debug.Log(string.Format("ChangeState state = {0}", state.ToString()));
        //Debug.Log(string.Format("State Role Name = {0}", CurRoleCtrl.gameObject.name));

        if (CurRoleCtrl.CurRoleType == RoleType.MainPlayer && state == RoleState.Idle)
        {
            AppDebug.Log(string.Format("ChangeState state = {0}", state.ToString()));
        }
        
        //Debug.Log("ChangeState CurRoleStateEnum = " + CurRoleStateEnum);

        if (CurRoleStateEnum == state)
            return;


        //先离开旧的状态
        if(m_CurRoleState != null)
        {
            //Debug.Log("ChangeState OnLeave = ");
            m_CurRoleState.OnLeave();
        }
        //更改当前状态枚举
        CurRoleStateEnum = state;

        //更改当前状态
        m_CurRoleState = m_RoleStateDic[state];

        //进入新的状态
        m_CurRoleState.OnEnter();

        //Debug.Log("ChangeState OnEnter");


    }







}
