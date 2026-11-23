using System;
using UnityEngine;

public class MonsterCreatorPoint : MonoBehaviour
{
    /// <summary>
    /// 最大刷怪数量
    /// </summary>
    [SerializeField]
    private int m_MaxCount;

    /// <summary>
    /// 怪物名称
    /// </summary>
    [SerializeField]
    private string monsterName;

    /// <summary>
    /// 当前数量
    /// </summary>
    private int m_CurrCount;

    private float m_PrevCreateTime = 0;

    void Start()
    {
        m_CurrCount = 0;
    }

    void Update()
    {
        if(m_CurrCount < m_MaxCount)
        {
            if (Time.time > m_PrevCreateTime + UnityEngine.Random.Range(1.5f, 3.5f))
            {
                m_PrevCreateTime = Time.time;

                //创建怪
                GameObject objClone = RoleMgr.Instance.LoadRole(monsterName, RoleType.Monster);
                objClone.transform.parent = transform;
                Vector3 randPosition = new Vector3(UnityEngine.Random.Range(-2.0f, 2.0f), 0, UnityEngine.Random.Range(-2.0f, 2.0f));
                //TransformPoint  将本地坐标转换到世界坐标
                objClone.transform.position = transform.TransformPoint(randPosition);

                //Debug.Log("objClone.transform.position = " + objClone.transform.position);

                RoleCtrl roleCtrl = objClone.GetComponent<RoleCtrl>();
                roleCtrl.BornPoint = objClone.transform.position;
                RoleInfoMaster roleInfo = new RoleInfoMaster();
                roleInfo.RoleServerID = DateTime.Now.Ticks;
                roleInfo.RoleID = 1;
                roleInfo.CurHp = roleInfo.MaxHp = 100;
                roleInfo.NickName = "偷书盗贼";

                RoleMonsterAI ai = new RoleMonsterAI(roleCtrl);

                roleCtrl.Init(RoleType.Monster, roleInfo, ai);
                roleCtrl.OnRoleDie = RoleDie;

                m_CurrCount++;
            }

        }

    }

    private void RoleDie(RoleCtrl ctrl)
    {
        m_CurrCount--;
        Destroy(ctrl.gameObject);
    }
}
