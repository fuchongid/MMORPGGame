using UnityEngine;

/// <summary>
/// 怪物AI
/// </summary>
public class RoleMonsterAI : IRoleAI
{
    /// <summary>
    /// 当前角色控制器
    /// </summary>
    public RoleCtrl CurrRole
    {
        get;
        set;
    }

    /// <summary>
    /// 下次巡逻时间
    /// </summary>
    private float m_NextPatrolTime = 0f;

    private float m_NextAttackTime = 0f;

    public RoleMonsterAI(RoleCtrl roleCtrl)
    {
        CurrRole = roleCtrl;

    }

    public void DoAI()
    {
        return;
        if (CurrRole.CurRoleFSMMgr.CurRoleStateEnum == RoleState.Die)
            return;

        if (CurrRole.LockEnemy == null)
        {
            if (CurrRole.CurRoleFSMMgr.CurRoleStateEnum == RoleState.Idle)
            {
                if (Time.time > m_NextPatrolTime)
                {
                    m_NextPatrolTime = Time.time + UnityEngine.Random.Range(5.0f, 10.0f);
                    //巡逻
                    Vector3 moveToPos = new Vector3(CurrRole.BornPoint.x + UnityEngine.Random.Range(CurrRole.PatroRange * -1, CurrRole.PatroRange),
                                            CurrRole.BornPoint.y,
                                            CurrRole.BornPoint.z + UnityEngine.Random.Range(CurrRole.PatroRange * -1, CurrRole.PatroRange));
                    CurrRole.MoveTo(moveToPos);
                }
            }

            //如果主角在怪的视野范围内
            if (Vector3.Distance(CurrRole.transform.position, GlobalInit.Instance.CurPlayer.transform.position) <= CurrRole.ViewRange)
            {
                CurrRole.LockEnemy = GlobalInit.Instance.CurPlayer;
            }

        }
        else
        {
            if(CurrRole.LockEnemy.CurRoleInfo.CurHp <= 0)
            {
                CurrRole.LockEnemy = null;
                return;
            }

            //如果有锁定敌人
            //1、如果和锁定敌人的视野范围超过视野范围，取消锁定
            if (Vector3.Distance(CurrRole.transform.position, GlobalInit.Instance.CurPlayer.transform.position) > CurrRole.ViewRange)
            {
                CurrRole.LockEnemy = null;
                return;
            }

            //2、如果在攻击范围内，直击攻击
            if (Vector3.Distance(CurrRole.transform.position, GlobalInit.Instance.CurPlayer.transform.position) <= CurrRole.AttackRange)
            {
                if (Time.time > m_NextPatrolTime && CurrRole.CurRoleFSMMgr.CurRoleStateEnum != RoleState.Attack)
                {
                    m_NextPatrolTime = Time.time + UnityEngine.Random.Range(3.0f, 5.0f);
                    CurrRole.ToAttack();
                }
                return;
            }


            //3、如果在视野范围之内，进行追击
            if (CurrRole.CurRoleFSMMgr.CurRoleStateEnum == RoleState.Idle)
            {
                Vector3 atkPos = new Vector3(CurrRole.LockEnemy.transform.position.x + UnityEngine.Random.Range(CurrRole.AttackRange * -1, CurrRole.AttackRange),
                                                CurrRole.LockEnemy.transform.position.y,
                                                CurrRole.LockEnemy.transform.position.z + UnityEngine.Random.Range(CurrRole.AttackRange * -1, CurrRole.AttackRange));
                CurrRole.MoveTo(atkPos);
            }


        }

    }




}
