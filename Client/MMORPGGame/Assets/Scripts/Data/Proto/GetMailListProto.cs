using System.Collections.Generic;


/// <summary>
/// 服务器返回邮件列表协议
/// <summary>
public struct GetMailListProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 1004; } }

	public int Code; //错误码
	public int Count; //邮件数量
	public List<Mail> MailList; //邮件列表
	public struct Mail
	{
		public int Id; //邮件ID
		public int Type; //邮件类型
		public string Detail; //邮件详情
	}


	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(Code);
			ms.WriteInt(Count);
			for (int i = 0; i < Count; i++)
			{
				ms.WriteInt(MailList[i].Id);
				ms.WriteInt(MailList[i].Type);
				ms.WriteUTF8String(MailList[i].Detail);
			}

			return ms.ToArray();
		}
	}
	public static GetMailListProto GetProto(byte[] buffer)
	{
		GetMailListProto proto = new GetMailListProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.MailList = new List<Mail>();
			proto.Code = ms.ReadInt();
			proto.Count = ms.ReadInt();
			for (int i = 0; i < proto.Count; i++)
			{
				Mail item0 = new Mail();
				item0.Id = ms.ReadInt();
				item0.Type = ms.ReadInt();
				item0.Detail = ms.ReadUTF8String();
				proto.MailList.Add(item0);
			}
			return proto;
		}
	}
}
