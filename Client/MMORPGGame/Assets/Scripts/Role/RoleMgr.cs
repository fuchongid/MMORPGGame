using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleMgr : Singleton<RoleMgr>
{
    //角色镜像字典
    private Dictionary<string, GameObject> m_Role = new Dictionary<string, GameObject> ();

    #region 根据角色的预设名称克隆角色
    /// <summary>
    /// 根据角色的预设名称克隆角色
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public GameObject LoadPlayer(string name)
    {
        GameObject obj = null;
        if(m_Role.ContainsKey(name))
        {
            obj = m_Role[name];
        }
        else
        {
            obj = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.Role, string.Format("Player/{0}", name));
            m_Role.Add(name, obj);
        }
        
        return obj;
    }
    #endregion


    public override void Dispose()
    {
        base.Dispose();

        m_Role.Clear();
    }

}
