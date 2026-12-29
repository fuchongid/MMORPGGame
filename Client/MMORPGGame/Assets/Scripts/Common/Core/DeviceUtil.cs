using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

/// <summary>
/// 设备信息
/// </summary>
public static class DeviceUtil
{
    //设备的唯一标识符
    /// <summary>
    /// 获取设备的唯一标识符
    /// </summary>
    public static string DeviceIdentifier
    {
        get
        {
            return SystemInfo.deviceUniqueIdentifier;
        }
    }

    /// <summary>
    /// 获取设备型号
    /// </summary>
    public static string DeviceModel
    {
        get
        {
#if UNITY_IOS && !UNITY_EDITOR
            return Device.generation.ToString();
#else
            return SystemInfo.deviceModel;
#endif
        }
    }

}
