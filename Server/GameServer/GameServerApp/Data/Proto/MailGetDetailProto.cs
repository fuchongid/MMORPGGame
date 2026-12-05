using System.Collections.Generic;


/// <summary>
/// 获取邮件详情协议
/// <summary>
public struct MailGetDetailProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 1002; } }

	public bool IsSuccess; //是否成功
	public string Name; //邮件名称
	public ushort ErrorCode; //错误编码
	public bool IsTest; //测试Bool
	public float TestFloat; //测试Float
	public double TestDouble; //测试Double
	public long TestLong; //测试Long
	public string TestString; //测试String

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteBool(IsSuccess);
			if (IsSuccess == true)
			{
				ms.WriteUTF8String(Name);
			}
			else
			{
				ms.WriteUShort(ErrorCode);
			}
			ms.WriteBool(IsTest);
			if (IsTest == true)
			{
				ms.WriteFloat(TestFloat);
				ms.WriteDouble(TestDouble);
			}
			else
			{
				ms.WriteLong(TestLong);
			}
			ms.WriteUTF8String(TestString);

			return ms.ToArray();
		}
	}
	public static MailGetDetailProto GetProto(byte[] buffer)
	{
		MailGetDetailProto proto = new MailGetDetailProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.IsSuccess = ms.ReadBool();
			if (proto.IsSuccess == true)
			{
				proto.Name = ms.ReadUTF8String();
			}
			else
			{
				proto.ErrorCode = ms.ReadUShort();
			}
			proto.IsTest = ms.ReadBool();
			if (proto.IsTest == true)
			{
				proto.TestFloat = ms.ReadFloat();
				proto.TestDouble = ms.ReadDouble();
			}
			else
			{
				proto.TestLong = ms.ReadLong();
			}
			proto.TestString = ms.ReadUTF8String();
			return proto;
		}
	}
}
