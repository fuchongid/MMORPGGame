
//=====================================================================================
// Create文件夹下，使用工具生成的类，不能修改，如需添加扩展属性和方法，在DBModel中添加Ext扩展文件
// 创建时间2026-12-24 16:11:00
//=====================================================================================
/// <summary>
/// Language实体
/// </summary>
public partial class LanguageEntity : AbstractEntity
{
	/// <summary>
	/// 模块
	/// <summary>
	public string Model { get; set; }

	/// <summary>
	/// Key
	/// <summary>
	public string Key { get; set; }

	/// <summary>
	/// 描述
	/// <summary>
	public string Desc { get; set; }

	/// <summary>
	/// 中文
	/// <summary>
	public string CN { get; set; }

	/// <summary>
	/// 英文
	/// <summary>
	public string EN { get; set; }

}
