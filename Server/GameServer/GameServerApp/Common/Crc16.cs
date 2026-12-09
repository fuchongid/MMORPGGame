
using System;

public static class Crc16
{
    /// <summary>
    /// CRC16-Modbus 校验
    /// </summary>
    /// <param name="data">需要校验的数据</param>
    /// <returns>16位CRC校验值</returns>
    public static ushort Calculate(byte[] data)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        ushort crc = 0xFFFF;

        for (int i = 0; i < data.Length; i++)
        {
            crc ^= data[i];

            for (int j = 0; j < 8; j++)
            {
                if ((crc & 0x0001) != 0)
                {
                    crc >>= 1;
                    crc ^= 0xA001;
                }
                else
                {
                    crc >>= 1;
                }
            }
        }

        return crc;
    }

    /// <summary>
    /// 验证数据的CRC16是否正确
    /// </summary>
    public static bool Verify(byte[] data, ushort crc)
    {
        return Calculate(data) == crc;
    }
}
