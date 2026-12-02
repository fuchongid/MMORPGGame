/// <summary>
/// 测试协议
/// 
/// </summary>
public struct TestProto : IProto
{
    /// <summary>
    /// 协议ID
    /// </summary>
    public ushort ProtoCode { get { return 1001; } }

    public int Id;
    public string Name;
    public int Type;
    public double Price;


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
