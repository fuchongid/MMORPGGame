using System;

/// <summary>
/// 定义常用委托
/// </summary>
public class DelegateDefine:Singleton<DelegateDefine>
{
    /// <summary>
    /// 场景加载完毕
    /// </summary>
    public Action OnSceneLoadCompleted;

    
}
