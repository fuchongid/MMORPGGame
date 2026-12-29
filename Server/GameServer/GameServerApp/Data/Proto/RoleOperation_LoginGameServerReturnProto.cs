using System.Collections.Generic;


/// <summary>
/// 服务器返回登录信息协议
/// <summary>
public struct RoleOperation_LoginGameServerReturnProto : IProto
{
	/// <summary>
	/// 协议ID
	/// </summary>
	public ushort ProtoCode { get { return 10002; } }

	public int RoleCount; //已有角色数量
	public List<RoleItem> RoleList; //角色项
	public struct RoleItem
	{
		public int RoleId; //角色编号
		public string RoleNickName; //角色昵称
		public ushort RoleJob; //角色职业
		public int RoleLevel; //角色等级
	}


	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(RoleCount);
			for (int i = 0; i < RoleCount; i++)
			{
				ms.WriteInt(RoleList[i].RoleId);
				ms.WriteUTF8String(RoleList[i].RoleNickName);
				ms.WriteUShort(RoleList[i].RoleJob);
				ms.WriteInt(RoleList[i].RoleLevel);
			}

			return ms.ToArray();
		}
	}
	public static RoleOperation_LoginGameServerReturnProto GetProto(byte[] buffer)
	{
		RoleOperation_LoginGameServerReturnProto proto = new RoleOperation_LoginGameServerReturnProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.RoleList = new List<RoleItem>();
			proto.RoleCount = ms.ReadInt();
			for (int i = 0; i < proto.RoleCount; i++)
			{
				RoleItem item0 = new RoleItem();
				item0.RoleId = ms.ReadInt();
				item0.RoleNickName = ms.ReadUTF8String();
				item0.RoleJob = ms.ReadUShort();
				item0.RoleLevel = ms.ReadInt();
				proto.RoleList.Add(item0);
			}
			return proto;
		}
	}
}
