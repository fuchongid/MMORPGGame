using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 攻击状态
/// </summary>
public class RoleStateIdle : RoleStateAbstract
{
    /// <summary>
    /// 构造函数需要继承基类的构造函数
    /// </summary>
    /// <param name="RoleFSMMgr"></param>
    public RoleStateIdle(RoleFSMMgr RoleFSMMgr) : base(RoleFSMMgr)
    {

    }

    //实现抽象方法

    /// <summary>
    /// 进入状态
    /// </summary>
    public override void OnEnter()
    {
        base.OnEnter();
        //播放待机动画
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetBool(ToAnimatorCondition.ToIdleNormal.ToString(), true);

       
    }

    /// <summary>
    /// 执行状态
    /// </summary>
    public override void OnUpdate()
    {
        base.OnUpdate();

        //Debug.Log("Idle Update");

        //当前动画状态
        CurRoleAnimatorStateInfo = CurRoleFSMMgr.CurRoleCtrl.CurAnimator.GetCurrentAnimatorStateInfo(0);

        if(CurRoleAnimatorStateInfo.IsName(RoleAnimatorName.Idle_Normal.ToString()))
        {
            this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), (int)RoleState.Idle);
        }
        else
        {
            //如果当前动画不是站立动画，将当前状态设置成0
            //（设置为0之后，动画状态机会根据参数重新设置动画，原因是因为有动画融合，就是同一个状态会出现两种动画）
            this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), 0);
        }

    }

    /// <summary>
    /// 离开状态
    /// </summary>
    public override void OnLeave()
    {
        base.OnLeave();
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetBool(ToAnimatorCondition.ToIdleNormal.ToString(), false);

    }
}
