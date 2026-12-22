using System;

namespace Utils.FC
{
    public class TimeUtil
    {
        #region 时间戳
        /// <summary>
        /// 获取当前时间戳
        /// </summary>
        /// <returns></returns>
        public static long GetTimestamp()
        {
            return GetUnixTimestampSeconds();
        }

        /// <summary>
        /// 获取时间戳
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static long GetTimestamp(DateTime dateTime)
        {
            return GetUnixTimestampSecondsByDate(dateTime);
        }

        /// <summary>
        /// 获取秒级时间戳（10位）
        /// </summary>
        /// <returns></returns>
        private static long GetUnixTimestampSeconds()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        /// <summary>
        /// 2. 获取毫秒级时间戳（13位）
        /// </summary>
        /// <returns></returns>
        private static long GetUnixTimestampMilliseconds()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        /// <summary>
        /// 将DateTime转换成秒级时间戳
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        private static long GetUnixTimestampSecondsByDate(DateTime dateTime)
        {
            long ts = new DateTimeOffset(dateTime).ToUnixTimeSeconds();
            return ts;
        }

        /// <summary>
        /// 将DateTime转换成毫秒级时间戳
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        private static long GetUnixTimestampMillisecondsByDate(DateTime dateTime)
        {
            long ts = new DateTimeOffset(dateTime).ToUnixTimeMilliseconds();
            return ts;
        }
        #endregion


    }
}
