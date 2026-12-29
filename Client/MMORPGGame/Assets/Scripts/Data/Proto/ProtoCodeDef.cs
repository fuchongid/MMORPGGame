/// <summary>
/// 协议编号定义
/// </summary>
public class ProtoCodeDef
{
	/// <summary>
	/// 客户端发送登录区服消息
	/// <summary>
	public const ushort RoleOperation_LoginGameServer = 10001;
	/// <summary>
	/// 服务器返回登录信息
	/// <summary>
	public const ushort RoleOperation_LoginGameServerReturn = 10002;
	/// <summary>
	/// 客户端发送创建角色消息
	/// <summary>
	public const ushort RoleOperation_CreateRole = 10003;
	/// <summary>
	/// 服务器返回创建角色消息
	/// <summary>
	public const ushort RoleOperation_CreateRoleReturn = 10004;
	/// <summary>
	/// 客户端发送删除角色消息
	/// <summary>
	public const ushort RoleOperation_DeleteRole = 10005;
	/// <summary>
	/// 服务器返回删除角色消息
	/// <summary>
	public const ushort RoleOperation_DeleteRoleReturn = 10006;
	/// <summary>
	/// 客户端发送进入游戏消息
	/// <summary>
	public const ushort RoleOperation_EnterGame = 10007;
	/// <summary>
	/// 服务器返回进入游戏消息
	/// <summary>
	public const ushort RoleOperation_EnterGameReturn = 10008;
	/// <summary>
	/// 客户端查询角色信息
	/// <summary>
	public const ushort RoleOperation_SelectRoleInfo = 10009;
	/// <summary>
	/// 服务器返回角色信息
	/// <summary>
	public const ushort RoleOperation_SelectRoleInfoReturn = 10010;
}
