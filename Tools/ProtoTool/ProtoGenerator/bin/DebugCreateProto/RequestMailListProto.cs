using System.Collections.Generic;


/// <summary>
/// 客户端请求邮件列表协议
/// <summary>
public struct RequestMailListProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 1003; } }


	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);

			return ms.ToArray();
		}
	}
	public static RequestMailListProto GetProto(byte[] buffer)
	{
		RequestMailListProto proto = new RequestMailListProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			return proto;
		}
	}
}
