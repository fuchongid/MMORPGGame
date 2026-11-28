
using System;
using System.Collections;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Http通讯管理
/// </summary>
public class NetWorkHttp : MonoBehaviour
{
    #region 继承MonoBehaviour的单例
    private static NetWorkHttp instance;
    public static NetWorkHttp Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("NetWorkHttp");
                DontDestroyOnLoad(go);
                instance = go.GetOrCreatComponent<NetWorkHttp>();
            }
            return instance;
        }
    }
    #endregion

    #region 属性
    /// <summary>
    /// Web请求回调
    /// </summary>
    private Action<CallBackArgs> m_CallBack;
    /// <summary>
    /// web请求回调数据
    /// </summary>
    private CallBackArgs cbArgs;

    /// <summary>
    /// 是否繁忙
    /// </summary>
    private bool m_IsBusy = false;
    /// <summary>
    /// 是否繁忙
    /// </summary>
    public bool IsBusy
    {
        get
        {
            return m_IsBusy;
        }
    }
    #endregion

    /// <summary>
    /// 在Start中初始化数据
    /// </summary>
    void Start()
    {
        cbArgs = new CallBackArgs();
    }

    #region 发送Web数据
    /// <summary>
    /// 发送Web数据
    /// </summary>
    /// <param name="url"></param>
    /// <param name="callBack">接收回调</param>
    /// <param name="isPost"></param>
    /// <param name="json"></param>
    public void SendData(string url, Action<CallBackArgs> callBack, bool isPost = false, string json = "")
    {
        if (IsBusy)
        {
            return;
        }

        m_IsBusy = true;

        m_CallBack = callBack;
        if (!isPost)
        {
            GetUrl(url);
        }
        else
        {
            PostUrl(url, json);
        }
    }
    #endregion

    #region Get请求
    /// <summary>
    /// 发送Get请求
    /// </summary>
    /// <param name="url"></param>
    private void GetUrl(string url)
    {
        StartCoroutine(Get(url));
    }

    private IEnumerator Get(string url)
    {

        //使用 UnityWebRequest.Get 而不是 new UnityWebRequest(url)
        //因为UnityWebRequest默认没有配置downloadHandler下载处理器
        //如果要自己new，就要在yield return之前自己配置一个：request.downloadHandler = new DownloadHandlerBuffer();

        //创建get请求
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            //发送请求并等待响应
            yield return request.SendWebRequest();
            ResultHandler(request);
        }

    }
    #endregion


    private void PostUrl(string url, string json)
    {
        StartCoroutine(Post(url, json));
    }

    IEnumerator Post(string url, string postData)
    {
        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] body = System.Text.Encoding.UTF8.GetBytes(postData);
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();
            ResultHandler(request);
        }
    }

    /// <summary>
    /// 处理返回结果
    /// </summary>
    /// <param name="request"></param>
    private void ResultHandler(UnityWebRequest request)
    {
        m_IsBusy = false;
        //处理结果
        if (request.result != UnityWebRequest.Result.Success)
        {
            if (m_CallBack != null)
            {
                cbArgs.HasError = true;
                cbArgs.ErrorMsg = $"HTTP {request.responseCode} {request.error}\n{request.downloadHandler?.text}";
                m_CallBack.Invoke(cbArgs);
            }
        }
        else
        {
            //获取文本数据
            if (m_CallBack != null)
            {
                string txtContent = request.downloadHandler.text;
                if (string.IsNullOrEmpty(txtContent))
                {
                    cbArgs.HasError = true;
                    cbArgs.ErrorMsg = "未请求到数据";
                }
                else
                {
                    cbArgs.HasError = false;
                    cbArgs.Json = txtContent;
                }
                m_CallBack.Invoke(cbArgs);
            }

            //获取二进制数据
            //byte[] data = request.downloadHandler.data;

        }
    }
}

/// <summary>
/// Web请求回调数据
/// 事件数据一般都继承EventArgs，主要作用是类型安全+符合框架约定
/// </summary>
public class CallBackArgs : EventArgs
{
    /// <summary>
    /// 是否有错
    /// </summary>
    public bool HasError;
    /// <summary>
    /// 错误原因
    /// </summary>
    public string ErrorMsg;
    /// <summary>
    /// Json数据
    /// </summary>
    public string Json;

}