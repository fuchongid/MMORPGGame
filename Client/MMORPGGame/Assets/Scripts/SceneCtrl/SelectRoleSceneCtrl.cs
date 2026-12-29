using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 选角场景控制器
/// </summary>
public class SelectRoleSceneCtrl : MonoBehaviour
{
    void Start()
    {
        DelegateDefine.Instance.OnSceneLoadOK?.Invoke();

        //添加socket监听
        SocketDispatcher.Instance.AddEventListener(ProtoCodeDef.RoleOperation_LoginGameServerReturn, OnLoginGameServerReturn);

        LoginGameServer();
    }

    void OnDestroy()
    {
        SocketDispatcher.Instance.RemoveEventListener(ProtoCodeDef.RoleOperation_LoginGameServerReturn, OnLoginGameServerReturn);
    }

    private void LoginGameServer()
    {
        ////发送登录消息
        RoleOperation_LoginGameServerProto proto = new RoleOperation_LoginGameServerProto();
        proto.AccountId = GlobalInit.Instance.CurrAccount.Id;
        NetWorkSocket.Instance.SendMsg(proto.ToArray());
    }


    private void OnLoginGameServerReturn(byte[] p)
    {
        RoleOperation_LoginGameServerReturnProto proto = RoleOperation_LoginGameServerReturnProto.GetProto(p);
        AppDebug.Log($"此账号上有{proto.RoleCount}个角色");

    }

    void Update()
    {
        
    }
}
