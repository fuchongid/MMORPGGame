/*
 2 * ==============================================================================
 3 *
 4 * Filename: StringUtil.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-27 21:01:41
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 类简介
/// </summary>
public static class StringUtil 
{
    
    public static int ToInt(this string str)
    {
        int temp = 0;
        int.TryParse(str, out temp);
        return temp;
    }
}
