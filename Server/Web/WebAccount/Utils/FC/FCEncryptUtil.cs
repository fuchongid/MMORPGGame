using System.Security.Cryptography;
using System.Text;

namespace Utils.FC
{
    /// <summary>
    /// 加密工具类
    /// </summary>
    public static class FCEncryptUtil
    {
        /// <summary>
        /// Md5加密
        /// </summary>
        /// <param name="rawData"></param>
        /// <returns></returns>
        public static string Md5(string rawData)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(rawData);
            byte[] hashBytes = MD5.HashData(bytes);
            string hashHex = Convert.ToHexString(hashBytes).ToLowerInvariant();
            return hashHex; 
        }
    }
}
