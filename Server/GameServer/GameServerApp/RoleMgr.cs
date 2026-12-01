using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServerApp
{
    public class RoleMgr
    {
        //私有构造函数，防止被实例化
        private RoleMgr()
        {
            m_AllRoles = new List<Role>();
        }

        #region 单例
        //锁对象，为了单例的线程安全
        private static object lock_obj = new object();
        private static RoleMgr instance;
        public static RoleMgr Instance
        {
            get
            {
                if (instance == null)   // 第一次检查（无锁，快）
                {
                    lock (lock_obj)
                    {
                        if (instance == null)   // 第二次检查（锁内，防重复）
                        {
                            instance = new RoleMgr();
                        }
                    }
                }
                return instance;
            }
        }

        //或者使用懒加载，其内置了线程安全构造
        //private static readonly Lazy<RoleMgr> _instance = new Lazy<RoleMgr>(() => new RoleMgr());
        //public static RoleMgr Instance => _instance.Value;

        #endregion

        
        private List<Role> m_AllRoles;
        /// <summary>
        /// 所有角色
        /// </summary>
        public List<Role> AllRoles
        {
            get
            {
                return m_AllRoles;
            }
        }

    }
}
