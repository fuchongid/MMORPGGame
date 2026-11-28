
//=====================================================================================
// Create文件夹下，使用工具生成的类，不能修改，如需添加扩展属性和方法，在DBModel中添加Ext扩展文件
// 创建时间2026-11-25 10:35:00
//=====================================================================================
/// <summary>
/// Job数据管理
/// </summary>
public partial class JobDBModel : AbstractDBModel<JobDBModel, JobEntity>
{
	/// <summary>
	/// 文件名称
	/// </summary>
	protected override string FileName
	{
		get { return "Job.data";}
	}

	/// <summary>
	/// 创建Job实体
	/// </summary>
	/// <param name="parser"></param>
	/// <returns></returns>
	protected override JobEntity MakeEntity(GameDataTableParser parser)
	{
		JobEntity entity = new JobEntity();
		entity.Id = parser.GetFiledValue("Id").ToInt();
		entity.Name = parser.GetFiledValue("Name");
		entity.HeadPic = parser.GetFiledValue("HeadPic");
		entity.JobPic = parser.GetFiledValue("JobPic");
		entity.PrefabName = parser.GetFiledValue("PrefabName");
		entity.Desc = parser.GetFiledValue("Desc");
		return entity;
	}
}
