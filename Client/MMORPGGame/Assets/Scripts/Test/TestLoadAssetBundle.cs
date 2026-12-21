using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;

public class TestLoadAssetBundle : MonoBehaviour
{
    void Start()
    {
        //同步加载AB包
        //AssetBundleMgr.Instance.LoadClone(@"Role/role_boss.assetbundle", "Role_Boss_1");

        //异步加载
        AssetBundleLoaderAsync async = AssetBundleMgr.Instance.LoadAsync(@"Role/role_boss.assetbundle", "Role_Boss_1");
        async.OnLoadComplete = (UnityEngine.Object obj) => { Instantiate(obj); };
    }
}
