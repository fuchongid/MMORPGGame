using System.Collections.Generic;
using static UnityEngine.EventSystems.EventTrigger;

/// <summary>
/// 
/// </summary>
/// <typeparam name="T">子类类型</typeparam>
/// <typeparam name="P">子类操作的Entity数据类</typeparam>
public abstract class AbstractDBModel<T, P>
    where T : class, new()    //子类需要实例化
    where P : AbstractEntity    //操作数据类需要继承AbstractEntity
{
    protected List<P> m_List;
    protected Dictionary<int, P> m_Dic;

    //单例
    private static T instance;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new T();
            }
            return instance;
        }
    }

    public AbstractDBModel() 
    {
        m_List = new List<P>();
        m_Dic = new Dictionary<int, P>();

        LoadData();
    }

    #region 需要子类实现的属性或方法
    /// <summary>
    /// 获取文件名称
    /// (从子类获取)
    /// </summary>
    protected abstract string FileName {  get; }

    /// <summary>
    /// 创建实体
    /// (从子类获取实体对象)
    /// </summary>
    /// <param name="parse"></param>
    /// <returns></returns>
    protected abstract P MakeEntity(GameDataTableParser parse);
    #endregion

    protected void LoadData()
    {
        //1.读取文件
        string path = string.Format(@"D:\Projects\UnityProjects\StudyCode\MMORPG_Study_Demo\Client\MMORPGGame\www\Data\{0}", FileName);
        using (GameDataTableParser parser = new GameDataTableParser(path))
        {
            while (!parser.Eof)
            {
                //创建实体
                P entity = MakeEntity(parser);
                m_List.Add( entity);
                m_Dic.Add(entity.Id, entity);
                parser.Next();
            }
        }
    }

    #region 获取数据
    /// <summary>
    /// 获取集合
    /// </summary>
    /// <returns></returns>
    public List<P> GetDataList()
    {
        return this.m_List;
    }

    /// <summary>
    /// 根据编号获取实体
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public P Get(int id)
    {
        if (m_Dic.ContainsKey(id))
        {
            return m_Dic[id];
        }
        return null;
    }
    #endregion

}
