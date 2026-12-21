
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class Menu
{
    [MenuItem("MMOTools/Settings")]
    public static void Settings()
    {
        SettingsWidow win = EditorWindow.GetWindow<SettingsWidow>();
        win.titleContent = new GUIContent("全局设置");
        win.Show();
    }

    /// <summary>
    /// 创建AssetBundle目录
    /// </summary>
    [MenuItem("MMOTools/AssetBundleCreate")]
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
