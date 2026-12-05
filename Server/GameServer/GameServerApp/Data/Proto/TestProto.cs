using System.Collections.Generic;


/// <summary>
/// 测试协议协议
/// <summary>
public struct TestProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 2005; } }

	public int Id; //物品id
	public string Name; //物品名称
	public int Type; //物品类型
	public double Price; //物品价格

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(Id);
			ms.WriteUTF8String(Name);
			ms.WriteInt(Type);
			ms.WriteDouble(Price);

			return ms.ToArray();
		}
	}
	public static TestProto GetProto(byte[] buffer)
	{
		TestProto proto = new TestProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.Id = ms.ReadInt();
			proto.Name = ms.ReadUTF8String();
			proto.Type = ms.ReadInt();
			proto.Price = ms.ReadDouble();
			return proto;
		}
	}
}
