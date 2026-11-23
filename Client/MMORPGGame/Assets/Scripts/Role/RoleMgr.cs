using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleMgr : Singleton<RoleMgr>
{
    //角色镜像字典
    //private Dictionary<string, GameObject> m_Role = new Dictionary<string, GameObject> ();

    #region 根据主角的预设名称加载角色
    /// <summary>
    /// 根据角色的预设名称克隆角色
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public GameObject LoadRole(string name, RoleType type)
    {
        GameObject obj = null;
        //if(m_Role.ContainsKey(name))
        //{
        //    obj = m_Role[name];
        //}
        //else
        //{
            string path = string.Empty;
            switch(type)
            {
                case RoleType.MainPlayer:
                    path = "Player";
                    break;
                case RoleType.Monster:
                    path = "Monster";
                    break;
            }

            obj = ResourcesMgr.Instance.Load(ResourcesMgr.ResourcesType.Role, string.Format("{0}/{1}", path, name));
            //m_Role.Add(name, obj);
        //}
        
        return obj;
    }
    #endregion


    public override void Dispose()
    {
        base.Dispose();
        //m_Role.Clear();
    }

}
