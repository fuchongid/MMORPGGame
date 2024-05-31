/*
 2 * ==============================================================================
 3 *
 4 * Filename: EnumDefine.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-27 21:11:58
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 场景类型
/// </summary>
public enum SceneType
{
    //登录场景
    Login,
    //主城场景
    City,
}

#region WindowUIType 窗口类型
/// <summary>
/// 窗口类型
/// </summary>
public enum WindowUIType
{
    /// <summary>
    /// 未设置
    /// </summary>
    None,
    /// <summary>
    /// 登录窗口
    /// </summary>
    Login,
    /// <summary>
    /// 注册窗口
    /// </summary>
    Reg,
    /// <summary>
    /// 角色界面
    /// </summary>
    RoleInfo


}
#endregion

#region WindowUIContainerType UI容器类型
/// <summary>
/// UI容器类型
/// </summary>
public enum WindowUIContainerType
{
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight,
    Center,
}
#endregion

#region WindowShowStyle 窗口的打开方式
/// <summary>
/// 窗口打开方式
/// </summary>
public enum WindowShowStyle
{   
    /// <summary>
    /// 正常打开
    /// </summary>
    Normal,
    /// <summary>
    /// 从中间放大
    /// </summary>
    CenterToBig,
    /// <summary>
    /// 从上往下
    /// </summary>
    FromTop,
    /// <summary>
    /// 从下往上
    /// </summary>
    FromDown,
    /// <summary>
    /// 从左往右
    /// </summary>
    FromLeft,
    /// <summary>
    /// 从右往左
    /// </summary>
    FromRight,
}
#endregion