using DG.Tweening;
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
        AppDebug.Log("RoleStateAttack OnEnter");
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.ToPhysicalAtk.ToString(), 1);
        //攻击朝向目标
        if (this.CurRoleFSMMgr.CurRoleCtrl.LockEnemy != null)
        {
            this.CurRoleFSMMgr.CurRoleCtrl.transform.LookAt(new Vector3(this.CurRoleFSMMgr.CurRoleCtrl.LockEnemy.transform.position.x,
                                                                        this.CurRoleFSMMgr.CurRoleCtrl.transform.position.y,
                                                                        this.CurRoleFSMMgr.CurRoleCtrl.LockEnemy.transform.position.z));
        }
    }

    private int normalizedCount = 0;

    /// <summary>
    /// 执行状态
    /// </summary>
    public override void OnUpdate()
    {
        base.OnUpdate();

        //Debug.Log("Attack Role Name = " + this.CurRoleFSMMgr.CurRoleCtrl.gameObject.name);

        //当前动画状态
        CurRoleAnimatorStateInfo = CurRoleFSMMgr.CurRoleCtrl.CurAnimator.GetCurrentAnimatorStateInfo(0);

        //因为这个update在其他状态下也会运行，所以这里的逻辑都需要在这个if里面去写，否则会影响到其他状态
        if (CurRoleAnimatorStateInfo.IsName(RoleAnimatorName.PhyAttack1.ToString()))
        {
            CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), (int)RoleState.Attack);

            AppDebug.Log("normalizedTime = " + CurRoleAnimatorStateInfo.normalizedTime);
            //攻击只一次(已经完整播放了一遍)
            if (CurRoleAnimatorStateInfo.normalizedTime > normalizedCount + 1)
            {
                /**
                 *  normalizedTime 表示"当前这个动画状态播放到了百分之几"，是一个归一化（规范化到 0~1 区间）的时间值。
                    0.0 = 动画刚开始（第 0 帧）
                    0.5 = 动画播到一半
                    1.0 = 动画播完一遍 
                    循环动画会超过 1，而不是重置回 0
                 */
                CurRoleFSMMgr.CurRoleCtrl.ToIdle();
                normalizedCount++;
            }
        }
        else
        {
            //防止前面其他的动画没有播放完，强行结束其他动画(CurState == 0会结束所有Animator动画的播放，因为所有的动画条件都不等于0)
            this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), 0);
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
