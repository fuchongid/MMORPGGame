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

	public ItemData Item; //自定义类型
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
			ms.WriteInt(Item.Id);
			ms.WriteUTF8String(Item.Name);
			ms.WriteUTF8String(Desc);

			return ms.ToArray();
		}
	}
	public static CustomProto GetProto(byte[] buffer)
	{
		CustomProto proto = new CustomProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.Item.Id = ms.ReadInt();
			proto.Item.Name = ms.ReadUTF8String();
			proto.Desc = ms.ReadUTF8String();
			return proto;
		}
	}
}
