
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class Menu
{
    [MenuItem("MMO工具/设置")]
    public static void Settings()
    {
        SettingsWidow win = EditorWindow.GetWindow<SettingsWidow>();
        win.titleContent = new GUIContent("全局设置");
        win.Show();
    }

    [MenuItem("MMO工具/语言设置")]
    public static void LanguageSetting()
    {
        LanguageSettingsWidow win = EditorWindow.GetWindow<LanguageSettingsWidow>();
        win.titleContent = new GUIContent("语言设置");
        win.Show();
    }

    /// <summary>
    /// 创建AssetBundle目录
    /// </summary>
    [MenuItem("MMO工具/资源打包工具")]
    public static void AssetBundleCreate()
    {
        //string path = Application.dataPath + "/../AssetBundles";
        //if(!Directory.Exists(path))
        //{
        //    Directory.CreateDirectory(path);
        //}
        

        AssetBundleWindow win = EditorWindow.GetWindow<AssetBundleWindow>();
        win.titleContent.text = "AssetBundle打包";
        win.Show();
    }
}
