using System.Collections.Generic;


/// <summary>
/// 增加物品协议
/// <summary>
public struct BagProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 2001; } }

	public int Id; //背包Id
	public string Name; //物品名称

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
	public static BagProto GetProto(byte[] buffer)
	{
		BagProto proto = new BagProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.Id = ms.ReadInt();
			proto.Name = ms.ReadUTF8String();
			return proto;
		}
	}
}
