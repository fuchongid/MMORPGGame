
//=====================================================================================
// Create文件夹下，使用工具生成的类，不能修改，如需添加扩展属性和方法，在DBModel中添加Ext扩展文件
// 创建时间2026-11-24 22:14:14
//=====================================================================================
/// <summary>
/// Product数据管理
/// </summary>
public partial class ProductDBModel : AbstractDBModel<ProductDBModel, ProductEntity>
{
	/// <summary>
	/// 文件名称
	/// </summary>
	protected override string FileName
	{
		get { return "Product.data";}
	}

	/// <summary>
	/// 创建Product实体
	/// </summary>
	/// <param name="parser"></param>
	/// <returns></returns>
	protected override ProductEntity MakeEntity(GameDataTableParser parser)
	{
		ProductEntity entity = new ProductEntity();
		entity.Id = parser.GetFiledValue("Id").ToInt();
		entity.Name = parser.GetFiledValue("Name");
		entity.Price = parser.GetFiledValue("Price").ToFloat();
		entity.PicName = parser.GetFiledValue("PicName");
		entity.Desc = parser.GetFiledValue("Desc");
		return entity;
	}
}
