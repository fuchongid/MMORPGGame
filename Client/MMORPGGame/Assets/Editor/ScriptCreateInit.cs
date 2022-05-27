using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;
using UnityEditor;

public class ScriptCreateInit : UnityEditor.AssetModificationProcessor
{
    private static void OnWillCreateAsset(string path) 
    {
        path = path.Replace(".meta", "");
        if(path.EndsWith(".cs"))
        {
            string strContent = File.ReadAllText(path);
            strContent = strContent.Replace("#AuthorName#", "FuChong").
                                    Replace("#CompanyName#", "闲好网络").
                                    Replace("#CreateTime#", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).
                                    Replace("#Version#", "v.1.0");
            File.WriteAllText(path, strContent);
            AssetDatabase.Refresh();
        }
    }
}
