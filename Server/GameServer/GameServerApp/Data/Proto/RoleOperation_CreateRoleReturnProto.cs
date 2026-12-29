using System.Collections.Generic;


/// <summary>
/// 服务器返回创建角色消息协议
/// <summary>
public struct RoleOperation_CreateRoleReturnProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 10004; } }

	public bool IsSuccess; //是否成功
	public short MessageId; //错误编号

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteBool(IsSuccess);
			if (IsSuccess == true)
			{
			}
			else
			{
				ms.WriteShort(MessageId);
			}

			return ms.ToArray();
		}
	}
	public static RoleOperation_CreateRoleReturnProto GetProto(byte[] buffer)
	{
		RoleOperation_CreateRoleReturnProto proto = new RoleOperation_CreateRoleReturnProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.IsSuccess = ms.ReadBool();
			if (proto.IsSuccess == true)
			{
			}
			else
			{
				proto.MessageId = ms.ReadShort();
			}
			return proto;
		}
	}
}
