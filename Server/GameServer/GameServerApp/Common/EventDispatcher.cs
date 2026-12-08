using System.Collections.Generic;

namespace GameServerApp.Common
{
    public class EventDispatcher : Singleton<EventDispatcher>
    {
        //委托原型(参数不固定)
        //服务器的委托参数，添加一个Role，让服务器知道是哪个客户端发过来的
        public delegate void OnActionHandler(Role role, byte[] buffer);

        //委托字典，将一类Action存放大一个List里面
        private Dictionary<ushort, List<OnActionHandler>> dic = new Dictionary<ushort, List<OnActionHandler>>();

        /// <summary>
        /// 添加监听
        /// </summary>
        /// <param name="protoCode"></param>
        /// <param name="handler"></param>
        public void AddEventListener(ushort protoCode, OnActionHandler handler)
        {
            if (dic.ContainsKey(protoCode))
            {
                dic[protoCode].Add(handler);
            }
            else
            {
                List<OnActionHandler> lst = new List<OnActionHandler>();
                lst.Add(handler);
                dic.Add(protoCode, lst);
            }
        }

        /// <summary>
        /// 移除监听
        /// </summary>
        /// <param name="protoCode"></param>
        /// <param name="handler"></param>
        public void RemoveEventListener(ushort protoCode, OnActionHandler handler)
        {
            if (dic.ContainsKey(protoCode))
            {
                dic[protoCode].Remove(handler);
                if (dic[protoCode].Count == 0)
                {
                    dic.Remove(protoCode);
                }
            }
        }

        /// <summary>
        /// 派发协议
        /// 派发的时候遍历所有添加了监听此actionID的Handler,然后执行
        /// 这些Handler在监听的时候存放到了list里面 dic[actionID].Add(handler)
        /// </summary>
        /// <param name="protoCode"></param>
        /// <param name="param"></param>
        public void Dispatch(ushort protoCode, Role role, byte[] buffer)
        {
            if (dic.ContainsKey(protoCode))
            {
                List<OnActionHandler> lstHandler = dic[protoCode];
                if (lstHandler != null && lstHandler.Count > 0)
                {
                    for (int i = 0; i < lstHandler.Count; i++)
                    {
                        if (lstHandler[i] != null)
                        {
                            lstHandler[i].Invoke(role, buffer);
                        }
                    }
                }
            }


        }
    }
}