using GameServerApp.Common;
using System;
using System.Collections.Generic;

namespace GameServerApp.DBModel
{
    /// <summary>
    /// 邮件系统数据管理类
    /// </summary>
    public class MailDBModel : Singleton<MailDBModel>
    {
        //初始化
        public void Init()
        {
            EventDispatcher.Instance.AddEventListener(ProtoCodeDef.RequestMailList, OnRequestList);
        }

        private void OnRequestList(Role role, byte[] buffer)
        {
            Console.WriteLine("客户端请求邮件列表");

            GetMailListProto proto = new GetMailListProto();
            proto.Code = 0;
            proto.Count = 10;
            List<GetMailListProto.Mail> list= new List<GetMailListProto.Mail>();
            for (int i = 0; i < proto.Count; i++)
            {
                GetMailListProto.Mail mail = new GetMailListProto.Mail();
                mail.Id = i;
                mail.Type = 0;
                mail.Detail = $"这是第{i}封邮件";
                list.Add(mail);
            }
            proto.MailList = list;

            role.Client_Socket.SendMsg(proto.ToArray());

        }
    }
}
