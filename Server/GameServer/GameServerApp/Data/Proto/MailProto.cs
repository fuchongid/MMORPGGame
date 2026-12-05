using System.Collections.Generic;


/// <summary>
/// 发送邮件协议
/// <summary>
public struct MailProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 1001; } }

	public int Id; //邮件Id
	public string Name; //邮件名称

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(Id);
			ms.WriteUTF8String(Name);

			return ms.ToArray();
		}
	}
	public static MailProto GetProto(byte[] buffer)
	{
		MailProto proto = new MailProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.Id = ms.ReadInt();
			proto.Name = ms.ReadUTF8String();
			return proto;
		}
	}
}
