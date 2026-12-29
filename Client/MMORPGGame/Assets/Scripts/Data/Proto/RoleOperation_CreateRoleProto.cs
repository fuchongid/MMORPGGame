using System.Collections.Generic;


/// <summary>
/// 客户端发送创建角色消息协议
/// <summary>
public struct RoleOperation_CreateRoleProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 10003; } }

	public ushort JobId; //职业ID
	public string RoleNickName; //角色名称

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteUShort(JobId);
			ms.WriteUTF8String(RoleNickName);

			return ms.ToArray();
		}
	}
	public static RoleOperation_CreateRoleProto GetProto(byte[] buffer)
	{
		RoleOperation_CreateRoleProto proto = new RoleOperation_CreateRoleProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.JobId = ms.ReadUShort();
			proto.RoleNickName = ms.ReadUTF8String();
			return proto;
		}
	}
}
