using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 死亡状态
/// </summary>
public class RoleStateDie : RoleStateAbstract
{
    /// <summary>
    /// 构造函数需要继承基类的构造函数
    /// </summary>
    /// <param name="RoleFSMMgr"></param>
    public RoleStateDie(RoleFSMMgr RoleFSMMgr) : base(RoleFSMMgr)
    {

    }

    /// <summary>
    /// 进入状态
    /// </summary>
    public override void OnEnter()
    {
        base.OnEnter();
        //播放待机动画
        AppDebug.Log("RoleStateDie OnEnter");
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetBool(ToAnimatorCondition.ToDie.ToString(), true);

    }

    /// <summary>
    /// 执行状态
    /// </summary>
    public override void OnUpdate()
    {
        base.OnUpdate();

        //当前动画状态
        CurRoleAnimatorStateInfo = CurRoleFSMMgr.CurRoleCtrl.CurAnimator.GetCurrentAnimatorStateInfo(0);

        if (CurRoleAnimatorStateInfo.IsName(RoleAnimatorName.Die.ToString()))
        {
            this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), (int)RoleState.Die);

            if (CurRoleAnimatorStateInfo.normalizedTime > 1)
            {
                //死亡动画播放完成
                CurRoleFSMMgr.CurRoleCtrl.OnRoleDie?.Invoke(this.CurRoleFSMMgr.CurRoleCtrl);
            }
        }
    }

    /// <summary>
    /// 离开状态
    /// </summary>
    public override void OnLeave()
    {
        base.OnLeave();
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetBool(ToAnimatorCondition.ToDie.ToString(), false);
    }

}
