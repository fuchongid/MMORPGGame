
//=====================================================================================
// Create文件夹下，使用工具生成的类，不能修改，如需添加扩展属性和方法，在DBModel中添加Ext扩展文件
// 创建时间2026-11-25 11:21:46
//=====================================================================================
/// <summary>
/// Job实体
/// </summary>
public partial class JobEntity : AbstractEntity
{
	/// <summary>
	/// 职业名称
	/// <summary>
	public string Name { get; set; }

	/// <summary>
	/// 头像
	/// <summary>
	public string HeadPic { get; set; }

	/// <summary>
	/// 职业半身像
	/// <summary>
	public string JobPic { get; set; }

	/// <summary>
	/// 预设名称
	/// <summary>
	public string PrefabName { get; set; }

	/// <summary>
	/// 描述
	/// <summary>
	public string Desc { get; set; }

}
