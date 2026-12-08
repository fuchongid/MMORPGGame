/// <summary>
/// 协议编号定义
/// </summary>
public class ProtoCodeDef
{
	/// <summary>
	/// 发送邮件
	/// <summary>
	public const ushort Mail = 1001;
	/// <summary>
	/// 获取邮件详情
	/// <summary>
	public const ushort MailGetDetail = 1002;
	/// <summary>
	/// 客户端请求邮件列表
	/// <summary>
	public const ushort RequestMailList = 1003;
	/// <summary>
	/// 服务器返回邮件列表
	/// <summary>
	public const ushort GetMailList = 1004;
	/// <summary>
	/// 增加物品
	/// <summary>
	public const ushort Bag = 2001;
	/// <summary>
	/// 删除物品
	/// <summary>
	public const ushort DeleteItem = 2002;
	/// <summary>
	/// 循环添加
	/// <summary>
	public const ushort Loop = 2003;
	/// <summary>
	/// 自定义类型
	/// <summary>
	public const ushort Custom = 2004;
	/// <summary>
	/// 测试协议
	/// <summary>
	public const ushort Test = 2005;
	/// <summary>
	/// 连接成功
	/// <summary>
	public const ushort ConnectSuccess = 3001;
}
