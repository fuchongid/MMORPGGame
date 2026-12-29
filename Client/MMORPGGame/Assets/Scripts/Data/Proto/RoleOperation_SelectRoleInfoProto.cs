using System.Collections.Generic;


/// <summary>
/// 客户端查询角色信息协议
/// <summary>
public struct RoleOperation_SelectRoleInfoProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 10009; } }

	public int RoleId; //角色编号

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(RoleId);

			return ms.ToArray();
		}
	}
	public static RoleOperation_SelectRoleInfoProto GetProto(byte[] buffer)
	{
		RoleOperation_SelectRoleInfoProto proto = new RoleOperation_SelectRoleInfoProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.RoleId = ms.ReadInt();
			return proto;
		}
	}
}
