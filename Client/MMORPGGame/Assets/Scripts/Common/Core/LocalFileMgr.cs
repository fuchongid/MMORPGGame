using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 本地文件管理
/// </summary>
public class LocalFileMgr : Singleton<LocalFileMgr>
{
#if UNITY_EDITOR

#if UNITY_STANDALONE_WIN
    public readonly string localFilePath = Application.dataPath + "/../../AssetBundles/Windows/";
#elif UNITY_ANDROID
    public readonly string localFilePath = Application.dataPath + "/../../AssetBundles/Android/";
#elif UNITY_IOS
    public readonly string localFilePath = Application.dataPath + "/../../AssetBundles/iOS/";
#endif

#elif UNITY_STANDALONE_WIN || UNITY_ANDROID || UNITY_IOS
    public readonly string localFilePath = Application.persistentDataPath + "/";
#endif

    /// <summary>
    /// 读取本地文件到字节数组
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public byte[] GetBuffer(string path)
    {
        byte[] buffer = null;

        //-------------
        //第1步：读取文件
        //-------------
        using (FileStream fs = new FileStream(path, FileMode.Open))
        {
            buffer = new byte[fs.Length];
            fs.Read(buffer, 0, buffer.Length);
        }
        return buffer;
    }



}
