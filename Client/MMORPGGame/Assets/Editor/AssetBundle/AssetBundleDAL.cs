using System.Collections.Generic;
using System.Xml.Linq;

//Data Access Layer（数据访问层）
/// <summary>
/// AssetBundle配置数据读取
/// </summary>
public class AssetBundleDAL
{
    /// <summary>
    /// xml路径
    /// </summary>
    private string m_Path;

    /// <summary>
    /// 返回的数据集合
    /// </summary>
    private List<AssetBundleEntity> m_List = null;

    public AssetBundleDAL(string path)
    {
        m_Path = path;
        m_List = new List<AssetBundleEntity>();
    }

    /// <summary>
    /// 返回xml数据
    /// </summary>
    /// <returns></returns>
    public List<AssetBundleEntity> GetList()
    {
        m_List.Clear();
        //读取xml，把数据添加到m_List里面
        XDocument xDoc = XDocument.Load(m_Path);
        //获取根节点
        XElement root = xDoc.Root;
        //获AssetBundle点
        XElement assetBundleNode = root.Element("AssetBundle");

        int index = 0;
        //所有Item节点的集合
        IEnumerable<XElement> itemLst = assetBundleNode.Elements("Item");
        foreach (XElement item in itemLst)
        {
            AssetBundleEntity entity = new AssetBundleEntity();
            entity.Key = "key" + ++index;
            entity.Name = item.Attribute("Name").Value;
            entity.Tag = item.Attribute("Tag").Value;
            entity.Version = item.Attribute("Version").Value.ToInt();
            entity.Size = item.Attribute("Size").Value.ToLong();
            entity.ToPath = item.Attribute("ToPath").Value;

            IEnumerable<XElement> pathList = item.Elements("Path");
            foreach (XElement path in pathList)
            {
                entity.PathList.Add(string.Format("Assets/{0}",path.Attribute("Value").Value));
            }
            m_List.Add(entity);
        }


        return m_List;
    }


    
}
