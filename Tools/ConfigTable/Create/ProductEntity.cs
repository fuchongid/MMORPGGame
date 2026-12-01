
//=====================================================================================
// Create文件夹下，使用工具生成的类，不能修改，如需添加扩展属性和方法，在DBModel中添加Ext扩展文件
// 创建时间2026-12-01 14:29:34
//=====================================================================================
/// <summary>
/// Product实体
/// </summary>
public partial class ProductEntity : AbstractEntity
{
	/// <summary>
	/// 商品名称
	/// <summary>
	public string Name { get; set; }

	/// <summary>
	/// 价格
	/// <summary>
	public float Price { get; set; }

	/// <summary>
	/// 图片名称
	/// <summary>
	public string PicName { get; set; }

	/// <summary>
	/// 描述
	/// <summary>
	public string Desc { get; set; }

}
