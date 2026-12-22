using System;
using System.Security.Cryptography;
using System.Text;

namespace Utils.FC
{
    /// <summary>
    /// 加密工具类
    /// </summary>
    public static class EncryptUtil
    {
        /// <summary>
        /// Md5加密
        /// </summary>
        /// <param name="rawData"></param>
        /// <returns></returns>
        public static string Md5(string rawData)
        {
            if(string.IsNullOrEmpty(rawData))
            {
                return null;
            }
            // 1. 将字符串转为 UTF-8 字节数组（避免中文/韩文乱码）
            byte[] bs = Encoding.UTF8.GetBytes(rawData);

            // 2. 创建 MD5 对象并计算哈希
            using (MD5 md5 = MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(bs);

                // 3. 转为 32 位十六进制字符串
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // "x2" 表示小写两位十六进制
                }
                return sb.ToString();
            }
        }
    }
}
