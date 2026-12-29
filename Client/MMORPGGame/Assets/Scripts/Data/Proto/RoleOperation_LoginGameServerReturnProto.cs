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
	public List<int> RoleIdList; //角色Id
	public List<string> RoleNickNameList; //角色昵称
	public List<ushort> JobIdList; //角色职业

	public byte[] ToArray()
	{
		using (MMOMemoryStream ms = new MMOMemoryStream())
		{
			ms.WriteUShort(ProtoCode);
			ms.WriteInt(RoleCount);
			for (int i = 0; i < RoleCount; i++)
			{
				ms.WriteInt(RoleIdList[i]);
				ms.WriteUTF8String(RoleNickNameList[i]);
				ms.WriteUShort(JobIdList[i]);
			}

			return ms.ToArray();
		}
	}
	public static RoleOperation_LoginGameServerReturnProto GetProto(byte[] buffer)
	{
		RoleOperation_LoginGameServerReturnProto proto = new RoleOperation_LoginGameServerReturnProto();

		using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
		{
			proto.RoleIdList = new List<int>();
			proto.RoleNickNameList = new List<string>();
			proto.JobIdList = new List<ushort>();
			proto.RoleCount = ms.ReadInt();
			for (int i = 0; i < proto.RoleCount; i++)
			{
				proto.RoleIdList.Add(ms.ReadInt());
				proto.RoleNickNameList.Add(ms.ReadUTF8String());
				proto.JobIdList.Add(ms.ReadUShort());
			}
			return proto;
		}
	}
}
