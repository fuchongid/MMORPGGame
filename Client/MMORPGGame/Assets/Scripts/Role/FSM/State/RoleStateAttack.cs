using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 攻击状态
/// </summary>
public class RoleStateAttack : RoleStateAbstract
{
    /// <summary>
    /// 构造函数需要继承基类的构造函数
    /// </summary>
    /// <param name="RoleFSMMgr"></param>
    public RoleStateAttack(RoleFSMMgr RoleFSMMgr) : base(RoleFSMMgr)
    {

    }

    //实现抽象方法

    /// <summary>
    /// 进入状态
    /// </summary>
    public override void OnEnter()
    {
        base.OnEnter();
        //播放攻击动画
        Debug.Log("RoleStateAttack OnEnter");
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.ToPhysicalAtk.ToString(), 1);
    }

    /// <summary>
    /// 执行状态
    /// </summary>
    public override void OnUpdate()
    {
        base.OnUpdate();

        //当前动画状态
        CurRoleAnimatorStateInfo = CurRoleFSMMgr.CurRoleCtrl.CurAnimator.GetCurrentAnimatorStateInfo(0);

        if (CurRoleAnimatorStateInfo.IsName(RoleAnimatorName.PhyAttack1.ToString()))
        {
            CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), (int)RoleState.Attack);
        }

        //攻击只一次
        if(CurRoleAnimatorStateInfo.normalizedTime > 1)
        {
            CurRoleFSMMgr.CurRoleCtrl.ToIdle();
        }


        #region Log curState
        //int curState = this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.GetInteger(ToAnimatorCondition.CurState.ToString());
        //Debug.Log("RoleStateAttack curState = " + curState);
        #endregion


    }

    /// <summary>
    /// 离开状态
    /// </summary>
    public override void OnLeave()
    {
        base.OnLeave();
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.ToPhysicalAtk.ToString(), 0);
    }


}
