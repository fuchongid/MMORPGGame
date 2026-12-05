using System.Collections.Generic;


/// <summary>
/// 连接成功协议
/// <summary>
public struct ConnectSuccessProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 3001; } }

	public bool IsSuccess; //是否连接成功
	public int ErrorCode; //错误码
	public string TimeStr; //连接时间

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteBool(IsSuccess);
			ms.WriteInt(ErrorCode);
			ms.WriteUTF8String(TimeStr);

			return ms.ToArray();
		}
	}
	public static ConnectSuccessProto GetProto(byte[] buffer)
	{
		ConnectSuccessProto proto = new ConnectSuccessProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.IsSuccess = ms.ReadBool();
			proto.ErrorCode = ms.ReadInt();
			proto.TimeStr = ms.ReadUTF8String();
			return proto;
		}
	}
}
