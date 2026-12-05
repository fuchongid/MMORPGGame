using System.Collections.Generic;


/// <summary>
/// 自定义类型协议
/// <summary>
public struct CustomProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 2004; } }

	public int ItemCount; //物品数量
	public List<ItemData> ItemList; //自定义类型
	public string Desc; //描述
	public struct ItemData
	{
		public int Id; //物品ID
		public string Name; //物品名称
	}


	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(ItemCount);
			for (int i = 0; i < ItemCount; i++)
			{
				ms.WriteInt(ItemList[i].Id);
				ms.WriteUTF8String(ItemList[i].Name);
			}
			ms.WriteUTF8String(Desc);

			return ms.ToArray();
		}
	}
	public static CustomProto GetProto(byte[] buffer)
	{
		CustomProto proto = new CustomProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.ItemList = new List<ItemData>();
			proto.ItemCount = ms.ReadInt();
			for (int i = 0; i < proto.ItemCount; i++)
			{
				ItemData item0 = new ItemData();
				item0.Id = ms.ReadInt();
				item0.Name = ms.ReadUTF8String();
				proto.ItemList.Add(item0);
			}
			proto.Desc = ms.ReadUTF8String();
			return proto;
		}
	}
}
