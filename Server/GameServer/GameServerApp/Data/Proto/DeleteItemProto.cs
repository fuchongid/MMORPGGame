using System.Collections.Generic;


/// <summary>
/// 删除物品协议
/// <summary>
public struct DeleteItemProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 2002; } }

	public int Id; //物品Id
	public long Count; //删除数量
	public float FFloat; //浮点型数据
	public double DDouble; //Double类型数据
	public bool BBool; //布尔类型数据
	public string SString; //字符串类型数据
	public int BByte; //字节数据

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(Id);
			ms.WriteLong(Count);
			ms.WriteFloat(FFloat);
			ms.WriteDouble(DDouble);
			ms.WriteBool(BBool);
			ms.WriteUTF8String(SString);
			ms.WriteInt(BByte);

			return ms.ToArray();
		}
	}
	public static DeleteItemProto GetProto(byte[] buffer)
	{
		DeleteItemProto proto = new DeleteItemProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.Id = ms.ReadInt();
			proto.Count = ms.ReadLong();
			proto.FFloat = ms.ReadFloat();
			proto.DDouble = ms.ReadDouble();
			proto.BBool = ms.ReadBool();
			proto.SString = ms.ReadUTF8String();
			proto.BByte = ms.ReadInt();
			return proto;
		}
	}
}
