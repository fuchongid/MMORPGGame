using System.Collections.Generic;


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
	public List<int> ItemIdList; //物品Id
	public float TestFloat; //测试Float
	public double TestDouble; //测试Double
	public long TestLong; //测试Long

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(ItemCount);
			for (int i = 0; i < ItemCount; i++)
			{
				ms.WriteInt(ItemIdList[i]);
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
			proto.ItemIdList = new List<int>();
			proto.ItemCount = ms.ReadInt();
			for (int i = 0; i < proto.ItemCount; i++)
			{
				proto.ItemIdList.Add(ms.ReadInt());
			}
			proto.TestFloat = ms.ReadFloat();
			proto.TestDouble = ms.ReadDouble();
			proto.TestLong = ms.ReadLong();
			return proto;
		}
	}
}
