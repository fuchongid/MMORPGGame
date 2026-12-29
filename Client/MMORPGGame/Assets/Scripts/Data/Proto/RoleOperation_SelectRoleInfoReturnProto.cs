using System.Collections.Generic;


/// <summary>
/// 服务器返回角色信息协议
/// <summary>
public struct RoleOperation_SelectRoleInfoReturnProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 10010; } }

	public bool IsSuccess; //
	public short MessageId; //错误编号
	public int RoleId; //角色编号
	public string RoleNickName; //角色昵称
	public ushort JobId; //职业编号
	public int Money; //元宝
	public int Gold; //金币
	public int Exp; //经验
	public int MaxHP; //最大HP
	public int MaxMP; //最大MP
	public int CurrHP; //当前HP
	public int CurrMP; //当前MP
	public int Attack; //攻击力
	public int Defense; //防御
	public int Hit; //命中
	public int Dodge; //闪避
	public int Cri; //暴击
	public int Res; //抗性
	public int Fighting; //综合战力

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteBool(IsSuccess);
			if (IsSuccess == true)
			{
				ms.WriteShort(MessageId);
				ms.WriteInt(RoleId);
				ms.WriteUTF8String(RoleNickName);
				ms.WriteUShort(JobId);
				ms.WriteInt(Money);
				ms.WriteInt(Gold);
				ms.WriteInt(Exp);
				ms.WriteInt(MaxHP);
				ms.WriteInt(MaxMP);
				ms.WriteInt(CurrHP);
				ms.WriteInt(CurrMP);
				ms.WriteInt(Attack);
				ms.WriteInt(Defense);
				ms.WriteInt(Hit);
				ms.WriteInt(Dodge);
				ms.WriteInt(Cri);
				ms.WriteInt(Res);
				ms.WriteInt(Fighting);
			}

			return ms.ToArray();
		}
	}
	public static RoleOperation_SelectRoleInfoReturnProto GetProto(byte[] buffer)
	{
		RoleOperation_SelectRoleInfoReturnProto proto = new RoleOperation_SelectRoleInfoReturnProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.IsSuccess = ms.ReadBool();
			if (proto.IsSuccess == true)
			{
				proto.MessageId = ms.ReadShort();
				proto.RoleId = ms.ReadInt();
				proto.RoleNickName = ms.ReadUTF8String();
				proto.JobId = ms.ReadUShort();
				proto.Money = ms.ReadInt();
				proto.Gold = ms.ReadInt();
				proto.Exp = ms.ReadInt();
				proto.MaxHP = ms.ReadInt();
				proto.MaxMP = ms.ReadInt();
				proto.CurrHP = ms.ReadInt();
				proto.CurrMP = ms.ReadInt();
				proto.Attack = ms.ReadInt();
				proto.Defense = ms.ReadInt();
				proto.Hit = ms.ReadInt();
				proto.Dodge = ms.ReadInt();
				proto.Cri = ms.ReadInt();
				proto.Res = ms.ReadInt();
				proto.Fighting = ms.ReadInt();
			}
			return proto;
		}
	}
}
