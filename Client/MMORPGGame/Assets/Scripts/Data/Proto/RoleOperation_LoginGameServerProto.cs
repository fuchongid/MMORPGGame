using System.Collections.Generic;


/// <summary>
/// 客户端发送登录区服消息协议
/// <summary>
public struct RoleOperation_LoginGameServerProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 10001; } }

	public int AccountId; //账户ID

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(AccountId);

			return ms.ToArray();
		}
	}
	public static RoleOperation_LoginGameServerProto GetProto(byte[] buffer)
	{
		RoleOperation_LoginGameServerProto proto = new RoleOperation_LoginGameServerProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.AccountId = ms.ReadInt();
			return proto;
		}
	}
}
