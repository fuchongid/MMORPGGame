
using System;
using System.Collections.Generic;

/// <summary>
/// Language扩展
/// </summary>
public partial class LanguageDBModel
{
    /// <summary>
    /// 当前语言
    /// </summary>
    public Language CurrLanguage { get ; set; }


    /// <summary>
    /// 根据模块和key获取值
    /// </summary>
    /// <param name="model"></param>
    /// <param name="key"></param>
    /// <returns></returns>
    public string GetText(string model, string key)
    {
        if (m_List != null && m_List.Count > 0)
        {
            for (int i = 0; i < m_List.Count; i++)
            {
                if (m_List[i].Model.Equals(model, StringComparison.CurrentCultureIgnoreCase) &&
                    m_List[i].Key.Equals(key, StringComparison.CurrentCultureIgnoreCase))
                {
                    switch (CurrLanguage)
                    {
                        case Language.CN:
                            return m_List[i].CN;
                        case Language.EN:
                            return m_List[i].EN;
                    }
                }
            }

        }
        return null;
    }

    /// <summary>
    /// 获取所有的模块
    /// </summary>
    /// <returns></returns>
    public List<string> GetModels()
    {
        if (m_List != null && m_List.Count > 0)
        {
            List<string> retList = new List<string>();
            for (int i = 0; i < m_List.Count; i++)
            {
                if (retList.Contains(m_List[i].Model))
                    continue;

                retList.Add(m_List[i].Model);
            }
            return retList;
        }
        return null;
    }

    /// <summary>
    /// 获取模块下所有的key
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public List<string> GetKeysByModel(string model)
    {
        if (m_List != null && m_List.Count > 0)
        {
            List<string> retList = new List<string>();
            for (int i = 0; i < m_List.Count; i++)
            {
                if (!m_List[i].Model.Equals(model, StringComparison.CurrentCultureIgnoreCase))
                    continue;

                retList.Add(m_List[i].Key);
            }
            return retList;
        }
        return null;
    }
}
