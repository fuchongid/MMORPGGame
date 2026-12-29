using System.Collections.Generic;


/// <summary>
/// 客户端发送删除角色消息协议
/// <summary>
public struct RoleOperation_DeleteRoleProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 10005; } }

	public int RoleId; //角色ID

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(RoleId);

			return ms.ToArray();
		}
	}
	public static RoleOperation_DeleteRoleProto GetProto(byte[] buffer)
	{
		RoleOperation_DeleteRoleProto proto = new RoleOperation_DeleteRoleProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.RoleId = ms.ReadInt();
			return proto;
		}
	}
}
