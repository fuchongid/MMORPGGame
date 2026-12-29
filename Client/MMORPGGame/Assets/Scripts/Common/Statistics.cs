using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 数据统计
/// </summary>
public class Statistics 
{
    /// <summary>
    /// 初始化
    /// </summary>
    public static void Init()
    {
        //appid
    }


    /// <summary>
    /// 注册
    /// </summary>
    /// <param name="userId">用户Id</param>
    /// <param name="nickName">用户名</param>
    public static void Reg(int userId, string nickName)
    {
    }

    /// <summary>
    /// 登录
    /// </summary>
    /// <param name="userId">用户Id</param>
    /// <param name="nickName">用户名</param>
    public static void Login(int userId, string nickName)
    {
    }

    /// <summary>
    /// 改名
    /// </summary>
    /// <param name="nickName">昵称</param>
    public static void ChangeNickName(string nickName)
    {
    }

    /// <summary>
    /// 升级
    /// </summary>
    /// <param name="level">等级</param>
    public static void UpLevel(int level)
    {
    }

    /// <summary>
    /// 任务开始
    /// </summary>
    /// <param name="taskId">任务Id</param>
    /// <param name="taskName">任务名称</param>
    public static void TaskBegin(int taskId, string taskName)
    {

    }

    /// <summary>
    /// 任务结束
    /// </summary>
    /// <param name="taskId">任务Id</param>
    /// <param name="taskName">任务名称</param>
    /// <param name="status">任务完成状态</param>
    public static void TaskEnd(int taskId, string taskName, int status)
    {

    }

    /// <summary>
    /// 关卡开始
    /// </summary>
    /// <param name="taskId"></param>
    /// <param name="taskName"></param>
    public static void GameLevelBegin(int taskId, string taskName)
    {

    }

    /// <summary>
    /// 关卡结束
    /// </summary>
    /// <param name="taskId"></param>
    /// <param name="taskName"></param>
    /// <param name="status">完成状态</param>
    /// <param name="star">完成星级</param>
    public static void GameLevelEnd(int taskId, string taskName, int status, int star)
    {

    }

    /// <summary>
    /// 充值开始
    /// </summary>
    /// <param name="orderId">订单号</param>
    /// <param name="productId">产品编号</param>
    /// <param name="money">充值金额</param>
    /// <param name="type">币种</param>
    /// <param name="virtualMoney">虚拟货币数量</param>
    /// <param name="channelId">渠道号</param>
    public static void ChargeBegin(string orderId, string productId, double money, string type, double virtualMoney, string channelId)
    {

    }

    /// <summary>
    /// 充值完成
    /// </summary>
    public static void ChargeEnd()
    {
        //参数从ChargeBegin里面取（将ChargeBegin的参数保存为私有变量）
    }

    /// <summary>
    /// 购买道具
    /// </summary>
    /// <param name="itemId">道具编号</param>
    /// <param name="itemName">道具名称</param>
    /// <param name="price">道具价格</param>
    /// <param name="count">道具数量</param>
    public static void BuyItem(int itemId, string itemName, int price, int count)
    {

    }

    /// <summary>
    /// 使用道具
    /// </summary>
    /// <param name="itemId">道具编号</param>
    /// <param name="itemName">道具名称</param>
    /// <param name="count">道具数量</param>
    /// <param name="useType">使用途径</param>
    public static void ItemUsed(int itemId, string itemName, int count, int useType)
    {

    }

    /// <summary>
    /// 自定义事件
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    public static void AddEvent(string key, string value)
    {

    }

}
