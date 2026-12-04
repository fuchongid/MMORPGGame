
/// <summary>
/// 循环添加协议
/// <summary>
public struct LoopProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 2003; } }

	public int ItemCount; //物品数量
	public int ItemId; //物品Id
	public string ItemName; //物品名称
	public float TestFloat; //测试Float
	public double TestDouble; //测试Double
	public long TestLong; //测试Long

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteInt(ItemCount);
			for (int i = 0; i < ItemCount; i++)
			{
				ms.WriteInt(ItemId);
				ms.WriteUTF8String(ItemName);
			}
			ms.WriteFloat(TestFloat);
			ms.WriteDouble(TestDouble);
			ms.WriteLong(TestLong);

			return ms.ToArray();
		}
	}
	public static LoopProto GetProto(byte[] buffer)
	{
		LoopProto proto = new LoopProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.ItemCount = ms.ReadInt();
			for (int i = 0; i < proto.ItemCount; i++)
			{
				proto.ItemId = ms.ReadInt();
				proto.ItemName = ms.ReadUTF8String();
			}
			proto.TestFloat = ms.ReadFloat();
			proto.TestDouble = ms.ReadDouble();
			proto.TestLong = ms.ReadLong();
			return proto;
		}
	}
}
