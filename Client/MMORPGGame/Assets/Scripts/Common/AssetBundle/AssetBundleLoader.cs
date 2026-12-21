using UnityEngine;

/// <summary>
/// 同步加载资源包
/// </summary>
public class AssetBundleLoader : System.IDisposable
{
    private AssetBundle bundle;

    public AssetBundleLoader(string assetBundlePath)
    {
        string fullPath = LocalFileMgr.Instance.localFilePath + assetBundlePath;
        bundle = AssetBundle.LoadFromMemory(LocalFileMgr.Instance.GetBuffer(fullPath));
    }
    

    public T LoadAsset<T>(string name) where T : UnityEngine.Object
    {
        if(bundle == null)
        {
            return default(T);
        }
        else
        {
            return bundle.LoadAsset<T>(name);
        }
    }

    public void Dispose()
    {
        if(bundle != null)
        {
            bundle.Unload(false);
        }
    }
}
