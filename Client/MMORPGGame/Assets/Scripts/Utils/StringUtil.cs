using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 类简介
/// </summary>
public static class StringUtil 
{
    
    /// <summary>
    /// 把string类型转换成int
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static int ToInt(this string str)
    {
        int temp = 0;
        int.TryParse(str, out temp);
        return temp;
    }

    /// <summary>
    /// 把string类型转换成float
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static float ToFloat(this string str)
    {
        float temp = 0;
        float.TryParse(str, out temp);
        return temp;
    }

    /// <summary>
    /// 把string类型转换成double
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static double ToDouble(this string str)
    {
        double temp = 0;
        double.TryParse(str, out temp);
        return temp;
    }

    /// <summary>
    /// 把string类型转换成long
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static long ToLong(this string str)
    {
        long temp = 0;
        long.TryParse(str, out temp);
        return temp;
    }
}
