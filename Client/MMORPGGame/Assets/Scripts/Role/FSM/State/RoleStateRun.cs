using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 攻击状态
/// </summary>
public class RoleStateRun : RoleStateAbstract
{
    /// <summary>
    /// 构造函数需要继承基类的构造函数
    /// </summary>
    /// <param name="RoleFSMMgr"></param>
    public RoleStateRun(RoleFSMMgr RoleFSMMgr) : base(RoleFSMMgr)
    {
    }

    /// <summary>
    /// 进入状态
    /// </summary>
    public override void OnEnter()
    {
        base.OnEnter();
        //播放待机动画
        //Debug.Log("Play Run OnEnter");
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetBool(ToAnimatorCondition.ToRun.ToString(), true);
    }

    /// <summary>
    /// 执行状态
    /// </summary>
    public override void OnUpdate()
    {
        base.OnUpdate();


        //当前动画状态
        CurRoleAnimatorStateInfo = CurRoleFSMMgr.CurRoleCtrl.CurAnimator.GetCurrentAnimatorStateInfo(0);

        if (CurRoleAnimatorStateInfo.IsName(RoleAnimatorName.Run.ToString()))
        {
            //Debug.Log("Play Run OnUpdate");
            this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), (int)RoleState.Run);

#region Log curState
            //int curState = this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.GetInteger(ToAnimatorCondition.CurState.ToString());
            //Debug.Log("curState = " + curState);
#endregion
        }
    }

    /// <summary>
    /// 离开状态
    /// </summary>
    public override void OnLeave()
    {
        base.OnLeave();
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetBool(ToAnimatorCondition.ToRun.ToString(), false);
    }
}
