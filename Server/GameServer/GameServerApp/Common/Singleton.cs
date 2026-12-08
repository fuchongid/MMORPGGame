using System;

namespace GameServerApp.Common
{
    /// <summary>
    /// 单例基类
    /// </summary>
    /// <typeparam name="T">单例类型</typeparam>
    public class Singleton<T> : IDisposable where T : new()
    {
        private static T instance;

        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new T();
                }
                return instance;
            }
        }

        //虚方法可以被子类继承
        public virtual void Dispose()
        {

        }

    }
}
