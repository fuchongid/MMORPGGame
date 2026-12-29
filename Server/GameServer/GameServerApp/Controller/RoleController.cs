using GameServerApp.Common;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServerApp.Controller
{
    public class RoleController : Singleton<RoleController>
    {
        public void Init()
        {
            //相关协议的监听
            EventDispatcher.Instance.AddEventListener(ProtoCodeDef.RoleOperation_LoginGameServer, OnLoginGameServerHandler);


        }

        public override void Dispose()
        {
            //移除监听
            EventDispatcher.Instance.RemoveEventListener(ProtoCodeDef.RoleOperation_LoginGameServer, OnLoginGameServerHandler);

        }

        /// <summary>
        /// 收到客户端发送的登录区服消息
        /// </summary>
        /// <param name="role"></param>
        /// <param name="buffer"></param>
        private void OnLoginGameServerHandler(Role role, byte[] buffer)
        {
            RoleOperation_LoginGameServerProto proto = RoleOperation_LoginGameServerProto.GetProto(buffer);
            LoginGameServerReturn(role, proto.AccountId);
        }

        private async void LoginGameServerReturn(Role role, int accountId)
        {
            RoleOperation_LoginGameServerReturnProto retProto = new RoleOperation_LoginGameServerReturnProto();
            //根据玩家账号查询玩家角色
            List<RoleEntity> lstEntity = await RoleDBModel.Instance.GetListWithTran(condition: $"AccountId='{accountId}'");
            if (lstEntity != null && lstEntity.Count > 0)
            {
                List<RoleOperation_LoginGameServerReturnProto.RoleItem> lstRoleItem = new List<RoleOperation_LoginGameServerReturnProto.RoleItem>();
                for (int i = 0; i < lstEntity.Count; i++)
                {
                    RoleEntity entity = lstEntity[i];
                    RoleOperation_LoginGameServerReturnProto.RoleItem roleitem = new RoleOperation_LoginGameServerReturnProto.RoleItem()
                    {
                        RoleId = entity.Id,
                        RoleNickName = entity.NickName,
                        RoleJob = (ushort)entity.JobId,
                        RoleLevel = (int)entity.Level,
                    }; 

                    lstRoleItem.Add(roleitem);
                }


                retProto.RoleCount = lstRoleItem.Count;
                retProto.RoleList = lstRoleItem;
            }
            else
            {
                retProto.RoleCount = 0;
            }
            role.Client_Socket.SendMsg(retProto.ToArray());
        }

        
    }
}
