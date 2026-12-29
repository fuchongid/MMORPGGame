using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LanguageSettingsWidow : EditorWindow
{
    private int index;
    private List<string> m_List = new List<string>();
    void OnEnable()
    {
        m_List.Add("CN");
        m_List.Add("EN");
    }


    void OnGUI()
    {
        //开启一个横行
        EditorGUILayout.BeginHorizontal("box");
        index = EditorGUILayout.Popup("语言", index, m_List.ToArray(), new GUILayoutOption[0]);
        EditorGUILayout.EndHorizontal();


        EditorGUILayout.BeginHorizontal();
        if(GUILayout.Button("保存", GUILayout.Width(100)))
        {
            EditorApplication.delayCall = OnSelectLanguageCallBack;
        }

        EditorGUILayout.EndHorizontal();
    }


    private void OnSelectLanguageCallBack()
    {
        string lan = m_List.ToArray()[index];

        LanguageDBModel.Instance.CurrLanguage = (Language)Enum.Parse(typeof(Language), lan);

        //找到所有多语言文本组件(这个方法只能找到当前场景中的资源)
        TextComp[] arr = FindObjectsByType<TextComp>(FindObjectsSortMode.None);

        for(int i = 0; i < arr.Length; i++)
        {
            arr[i].Refresh();
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }
}
