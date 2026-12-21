using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

/// <summary>
/// AssetBundle管理窗口
/// </summary>
public class AssetBundleWindow : EditorWindow
{
    private AssetBundleDAL m_Dal;
    private List<AssetBundleEntity> m_List;

    //标记在选中的时候哪些内容被选中了
    private Dictionary<string, bool> m_Dic;

    //资源类型
    private string[] arrTag = { "All", "Scene", "Role", "Effect", "Audio", "None" };
    //当前选中个类型
    private int tagIndex = 0;
    //构建平台
    private string[] arrBuildTarge = { "Windows", "Android", "IOS" };

    //当前构建平台
#if UNITY_STANDALONE_WIN
    private BuildTarget target = BuildTarget.StandaloneWindows;
    private int buildTargetIndex = 0;
#elif UNITY_ANDROID
    private BuildTarget target = BuildTarget.Android;
    private int buildTargetIndex = 1;
#elif UNITY_IOS
    private BuildTarget target = BuildTarget.iOS;
    private int buildTargetIndex = 2;
#endif


    private Vector2 scrollPos;

    void OnEnable()
    {
        //Application.dataPath  这个参数不能放到构造函数中去用，因为有可能这时候还没有值，所以放到OnEnable中
        string xmlPath = Application.dataPath + @"\Editor\AssetBundle\AssetBundleConfig.xml";
        m_Dal = new AssetBundleDAL(xmlPath);
        m_List = m_Dal.GetList();

        m_Dic = new Dictionary<string, bool>();

        for (int i = 0; i < m_List.Count; i++)
        {
            AssetBundleEntity entity = m_List[i];
            //默认都选中
            m_Dic[m_List[i].Key] = true;
        }
    }

    /// <summary>
    /// 绘制窗口
    /// </summary>
    private void OnGUI()
    {
        if (m_List == null)
            return;

        #region 按钮行
        GUILayout.BeginHorizontal("box");

        //绘制下拉框
        tagIndex = EditorGUILayout.Popup(tagIndex, arrTag, GUILayout.Width(100));
        if (GUILayout.Button("选定资源类型", GUILayout.Width(100)))
        {
            EditorApplication.delayCall = OnSelectTagCallBack;
        }

        buildTargetIndex = EditorGUILayout.Popup(buildTargetIndex, arrBuildTarge, GUILayout.Width(100));
        if (GUILayout.Button("选定打包平台", GUILayout.Width(100)))
        {
            EditorApplication.delayCall = OnSelectTargetCallBack;
        }

        if (GUILayout.Button("打AB包", GUILayout.Width(100)))
        {
            EditorApplication.delayCall = OnAssetBundleCallBack;
        }

        if (GUILayout.Button("清空AB包资源", GUILayout.Width(100)))
        {
            EditorApplication.delayCall = OnClearAssetBundleCallBack;
        }

        //EditorGUILayout.Space();


        GUILayout.EndHorizontal();
        #endregion

        #region 标题
        GUILayout.BeginHorizontal("box");
        GUILayout.Label("包名");
        GUILayout.Label("标记", GUILayout.Width(100));
        GUILayout.Label("保存路径", GUILayout.Width(100));
        GUILayout.Label("版本", GUILayout.Width(100));
        GUILayout.Label("大小", GUILayout.Width(100));
        GUILayout.EndHorizontal();
        #endregion

        GUILayout.BeginVertical("box");
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        //内容
        for (int i = 0; i < m_List.Count; i++)
        {
            AssetBundleEntity entity = m_List[i];
            GUILayout.BeginHorizontal("box");
            m_Dic[entity.Key] = GUILayout.Toggle(m_Dic[entity.Key], "", GUILayout.Width(20));
            GUILayout.Label(entity.Name);
            GUILayout.Label(entity.Tag, GUILayout.Width(100));
            GUILayout.Label(entity.ToPath, GUILayout.Width(100));
            GUILayout.Label(entity.Version.ToString(), GUILayout.Width(100));
            GUILayout.Label(entity.Size.ToString(), GUILayout.Width(100));
            GUILayout.EndHorizontal();

            foreach (string path in entity.PathList)
            {
                GUILayout.BeginHorizontal("box");
                GUILayout.Space(40);
                GUILayout.Label(path);
                GUILayout.EndHorizontal();
            }

        }

        EditorGUILayout.EndScrollView();

        GUILayout.EndVertical();

    }

    //选定Tag回调
    private void OnSelectTagCallBack()
    {
        switch (tagIndex)
        {
            case 0: //全选
                foreach (AssetBundleEntity entity in m_List)
                {
                    m_Dic[entity.Key] = true;
                }
                break;
            case 1: //场景
                foreach (AssetBundleEntity entity in m_List)
                {
                    //System.StringComparison.CurrentCultureIgnoreCase  忽略大小写
                    m_Dic[entity.Key] = entity.Tag.Equals("Scene", System.StringComparison.CurrentCultureIgnoreCase);
                }
                break;
            case 2: //角色
                foreach (AssetBundleEntity entity in m_List)
                {
                    m_Dic[entity.Key] = entity.Tag.Equals("Role", System.StringComparison.CurrentCultureIgnoreCase);
                }
                break;
            case 3: //特效
                foreach (AssetBundleEntity entity in m_List)
                {
                    m_Dic[entity.Key] = entity.Tag.Equals("Effect", System.StringComparison.CurrentCultureIgnoreCase);
                }
                break;
            case 4: //音效
                foreach (AssetBundleEntity entity in m_List)
                {
                    m_Dic[entity.Key] = entity.Tag.Equals("Audio", System.StringComparison.CurrentCultureIgnoreCase);
                }
                break;
            case 5: //无
                foreach (AssetBundleEntity entity in m_List)
                {
                    m_Dic[entity.Key] = false;
                }
                break;
            default:
                break;

        }
    }

    //选定构建平台回调
    private void OnSelectTargetCallBack()
    {
        switch(buildTargetIndex)
        {
            case 0:
                target = BuildTarget.StandaloneWindows;
                break;
            case 1:
                target = BuildTarget.Android;
                break;
            case 2:
                target = BuildTarget.iOS;
                break;
            default:
                break;

        }
    }

    //打包回调
    private void OnAssetBundleCallBack()
    {
        //需要打包的对象
        List<AssetBundleEntity> lstNeedBuild = new List<AssetBundleEntity>();
        foreach (AssetBundleEntity entity in m_List)
        {
            //这个资源是选中的资源
            if (m_Dic[entity.Key])
            {
                lstNeedBuild.Add(entity);
            }
        }

        for(int i = 0; i < lstNeedBuild.Count; i++)
        {
            Debug.LogFormat("正在打包 {0}/{1}", i + 1, lstNeedBuild.Count);
            BuildAssetBundle(lstNeedBuild[i]);
        }

        Debug.Log("打包完毕");
    }

    /// <summary>
    /// 打包方法
    /// </summary>
    /// <param name="entity"></param>
    private void BuildAssetBundle(AssetBundleEntity entity)
    {
        AssetBundleBuild[] arrBuild = new AssetBundleBuild[1];
        AssetBundleBuild build= new AssetBundleBuild();

        //报名
        build.assetBundleName = entity.Name;
        //后缀
        build.assetBundleVariant = entity.Tag.Equals("Scene", StringComparison.InvariantCultureIgnoreCase) ? "unity3d" : "assetbundle";
        //资源路径
        build.assetNames = entity.PathList.ToArray();
        arrBuild[0] = build;
        //存储路径
        string toPath = Application.dataPath + "/../../AssetBundles/" + arrBuildTarge[buildTargetIndex] + entity.ToPath;

        //创建目标路径
        if(! Directory.Exists(toPath))
        {
            Directory.CreateDirectory(toPath);
        }

        //打包
        BuildPipeline.BuildAssetBundles(toPath, arrBuild, BuildAssetBundleOptions.None, target);

    }

    //清空AB包资源
    private void OnClearAssetBundleCallBack()
    {
        string path = Application.dataPath + "/../../AssetBundles/" + arrBuildTarge[buildTargetIndex];
        if (Directory.Exists(path))
        {
            Directory.Delete(path, true);
        }
        Debug.Log("清空完毕");
    }
}

