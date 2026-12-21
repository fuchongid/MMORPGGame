using System.Collections;
using UnityEngine;

/// <summary>
/// 异步加载
/// 因为要用到协程，所以继承MonoBehavior
/// </summary>
public class AssetBundleLoaderAsync : MonoBehaviour
{
    private string m_FullPath;
    private string m_Name;

    private AssetBundleCreateRequest request;
    private AssetBundle bundle;

    public System.Action<UnityEngine.Object> OnLoadComplete; 
    public void Init(string path, string name)
    {
        m_FullPath = LocalFileMgr.Instance.localFilePath + path;
        m_Name = name;  

    }

    void Start()
    {
        StartCoroutine(Load());
    }

    private IEnumerator Load()
    {
        request = AssetBundle.LoadFromMemoryAsync(LocalFileMgr.Instance.GetBuffer(m_FullPath));
        yield return request;
        bundle = request.assetBundle;
        if(OnLoadComplete != null)
        {
            OnLoadComplete(bundle.LoadAsset(m_Name));
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        if(bundle != null)
        {
            bundle.Unload(false);
        }
        m_FullPath = null;
        m_Name = null;
        
    }
}

