using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 主角AI
/// </summary>
public class RoleMainPlayerCityAI : IRoleAI
{
    public RoleCtrl CurrRole 
    {
        get;
        set;
    }

    public RoleMainPlayerCityAI(RoleCtrl roleCtrl)
    {
        CurrRole = roleCtrl;

    }

    public void DoAI()
    {
        //1.如果有锁定敌人进行攻击
        if(CurrRole.LockEnemy != null)
        {
            //Debug.Log("EnemyHp = " + CurrRole.LockEnemy.CurRoleInfo.CurHp);

            if(CurrRole.LockEnemy.CurRoleInfo.CurHp <= 0)
            {
                CurrRole.LockEnemy = null;
                return;
            }

            if(CurrRole.CurRoleFSMMgr.CurRoleStateEnum != RoleState.Attack)
            {
                AppDebug.Log("CurRoleStateEnum_111 = " + CurrRole.CurRoleFSMMgr.CurRoleStateEnum.ToString());
                CurrRole.ToAttack();
            }
        }
    }

}
