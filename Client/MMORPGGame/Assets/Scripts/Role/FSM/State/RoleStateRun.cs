using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 攻击状态
/// </summary>
public class RoleStateRun : RoleStateAbstract
{
    /// <summary>
    /// 转身速度
    /// </summary>
    private float m_RotationSpeed = 0.2f;

    /// <summary>
    /// 转身的目标方向
    /// </summary>
    private Quaternion m_TargetQuaternion;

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
        AppDebug.Log("RoleStateRun OnEnter");
        m_RotationSpeed = 0;
        this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetBool(ToAnimatorCondition.ToRun.ToString(), true);
    }

    /// <summary>
    /// 执行状态
    /// </summary>
    public override void OnUpdate()
    {
        base.OnUpdate();

        //Debug.Log("Run Update");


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
        else
        {
            //防止前面其他的动画没有播放完，强行结束其他动画
            this.CurRoleFSMMgr.CurRoleCtrl.CurAnimator.SetInteger(ToAnimatorCondition.CurState.ToString(), 0);
        }

        Vector3 targetPos = CurRoleFSMMgr.CurRoleCtrl.TargetPos;
        Vector3 curPos = CurRoleFSMMgr.CurRoleCtrl.transform.position;

        //Debug.Log("TargetPos = " + targetPos);
        //Debug.Log("CurPos = " + curPos);

        if (Vector3.Distance(new Vector3(targetPos.x, 0, targetPos.z), new Vector3(curPos.x, 0, curPos.z)) > 0.1f)
        {
            //确定朝向
            Vector3 direction = targetPos - curPos;
            //归一化
            direction = direction.normalized;
            direction = direction * Time.deltaTime * this.CurRoleFSMMgr.CurRoleCtrl.Speed;
            direction.y = 0;

            //X和Z轴朝向目标点
            //transform.LookAt(new Vector3(m_TargetPos.x, transform.position.y, m_TargetPos.z));
            //转身过程
            if (m_RotationSpeed <= 1)
            {
                m_RotationSpeed += 10f * Time.deltaTime;
                //到目标需要旋转的角度
                m_TargetQuaternion = Quaternion.LookRotation(direction);
                //计算插值，算出当前帧需要旋转的角度
                this.CurRoleFSMMgr.CurRoleCtrl.transform.rotation = Quaternion.Lerp(this.CurRoleFSMMgr.CurRoleCtrl.transform.rotation, m_TargetQuaternion, m_RotationSpeed);

                //如果离目标角度 <1 就不旋转了，防止出现点击移动的反方向，朝向
                if(Quaternion.Angle(CurRoleFSMMgr.CurRoleCtrl.transform.rotation, m_TargetQuaternion) < 1)
                {
                    m_RotationSpeed = 0;
                }


            }

            //强制把当前 Transform 组件上的最新位置、旋转和缩放，立刻同步到物理引擎内部的数据结构中,
            //如果不同步，可能会导致位置被重置到原点的情况出现
            //Physics.SyncTransforms();
            //Debug.Log("CurPos_1 = " + CurRoleFSMMgr.CurRoleCtrl.transform.position);
            this.CurRoleFSMMgr.CurRoleCtrl.CharacterController.Move(direction);
            //Debug.Log("CurPos_2 = " + CurRoleFSMMgr.CurRoleCtrl.transform.position);

            //Debug.Log("Run");

        }
        else
        {
            //Debug.Log("Stop");
            //停止移动
            this.CurRoleFSMMgr.CurRoleCtrl.ToIdle();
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
