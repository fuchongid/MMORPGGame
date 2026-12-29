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
        AppDebug.Log("RoleStateIdle OnEnter");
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
            //其实这里就是
            //this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger("CurState", (int)RoleState.Idle);
            //这里的ToAnimatorCondition.CurState.ToString() 就是 "CurState"
            this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), (int)RoleState.Idle);

        }
        else
        {
            //如果当前动画不是站立动画，将当前状态设置成0
            //（设置为0之后，动画状态机会根据参数重新设置动画，原因是因为有动画融合，就是同一个状态会出现两种动画）
            /**
             *  设为 0 = 告诉 Animator "现在是过渡/未确定态，先别按旧状态走"。
             *  它避免了"参数还停在旧状态 → 状态机误判 → 动画抖动/卡死"的问题，
             *  让下一帧能够根据真实播放的动画重新校准，是一种"每帧自纠正"的防御性写法。 
             */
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
