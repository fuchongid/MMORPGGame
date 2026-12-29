
//=====================================================================================
// Create文件夹下，使用工具生成的类，不能修改，如需添加扩展属性和方法，在DBModel中添加Ext扩展文件
// 创建时间2026-12-24 16:11:00
//=====================================================================================
/// <summary>
/// Language数据管理
/// </summary>
public partial class LanguageDBModel : AbstractDBModel<LanguageDBModel, LanguageEntity>
{
	/// <summary>
	/// 文件名称
	/// </summary>
	protected override string FileName
	{
		get { return "Language.data";}
	}

	/// <summary>
	/// 创建Language实体
	/// </summary>
	/// <param name="parser"></param>
	/// <returns></returns>
	protected override LanguageEntity MakeEntity(GameDataTableParser parser)
	{
		LanguageEntity entity = new LanguageEntity();
		entity.Id = parser.GetFiledValue("Id").ToInt();
		entity.Model = parser.GetFiledValue("Model");
		entity.Key = parser.GetFiledValue("Key");
		entity.Desc = parser.GetFiledValue("Desc");
		entity.CN = parser.GetFiledValue("CN");
		entity.EN = parser.GetFiledValue("EN");
		return entity;
	}
}
