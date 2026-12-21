using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SettingsWidow : EditorWindow
{
    private List<MacroItem> m_List = new List<MacroItem>();
    private Dictionary<string, bool> m_Dic = new Dictionary<string, bool>();
    private string m_Macro = null;

    private void OnEnable()
    {
        //GetScriptingDefineSymbolsForGroup这个只能方法放到生命周期函数里面是安全的，
        //如果放到构造函数，可能会有一些资源没有准备好，会报错
        m_Macro = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.Standalone);

        Debug.Log("m_Macro = " + m_Macro);

        m_List.Clear();
        m_List.Add(new MacroItem() { Name = "DEBUG_MODEL", DisplayName = "调试模式", IsDebug = true, IsRelease = false });
        m_List.Add(new MacroItem() { Name = "DEBUG_LOG", DisplayName = "打印日志", IsDebug = true, IsRelease = false });
        m_List.Add(new MacroItem() { Name = "STAT_TD", DisplayName = "开启统计", IsDebug = false, IsRelease = true });

        for (int i = 0; i < m_List.Count; i++)
        {
            bool isSelect = false;
            if (!string.IsNullOrEmpty(m_Macro) && m_Macro.IndexOf(m_List[i].Name) != -1)
            {
                isSelect = true;
            }
            var item = m_List[i];
            m_Dic.Add(item.Name, isSelect);
        }
    }


    void OnGUI()
    {
        foreach(var item in m_List)
        {
            EditorGUILayout.BeginHorizontal("box");
            //复选框：Toggle(是否选中，复选框文本)
            m_Dic[item.Name] = GUILayout.Toggle(m_Dic[item.Name], item.DisplayName);

            EditorGUILayout.EndHorizontal();
        }

        //开启一个横行
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("保存", GUILayout.Width(100)))
        {
            SaveMacro();
        }

        if (GUILayout.Button("调试模式", GUILayout.Width(100)))
        {
            foreach (var item in m_List)
            {
                m_Dic[item.Name] = item.IsDebug;
            }
            SaveMacro();
        }

        if (GUILayout.Button("发布模式", GUILayout.Width(100)))
        {
            foreach (var item in m_List)
            {
                m_Dic[item.Name] = item.IsRelease;
            }
            SaveMacro();
        }

        EditorGUILayout.EndHorizontal();
    }

    private void SaveMacro()
    {
        m_Macro = string.Empty;

        foreach (var item in m_List)
        {
            if(m_Dic[item.Name] == true)
            {
                m_Macro += $"{item.Name};";
            }
        }
        PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Standalone, m_Macro);
        PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android, m_Macro);
        PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.iOS, m_Macro);
    }

    /// <summary>
    /// 宏项目
    /// </summary>
    public class MacroItem
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 显示名称
        /// </summary>
        public string DisplayName;

        /// <summary>
        /// 是否调试项
        /// </summary>
        public bool IsDebug;

        /// <summary>
        /// 是否发布项
        /// </summary>
        public bool IsRelease;
    }

}
