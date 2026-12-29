using System.Collections.Generic;


/// <summary>
/// 服务器返回删除角色消息协议
/// <summary>
public struct RoleOperation_DeleteRoleReturnProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 10006; } }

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
	public static RoleOperation_DeleteRoleReturnProto GetProto(byte[] buffer)
	{
		RoleOperation_DeleteRoleReturnProto proto = new RoleOperation_DeleteRoleReturnProto();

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
