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
