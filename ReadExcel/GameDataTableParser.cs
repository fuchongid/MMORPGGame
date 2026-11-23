using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadExcel
{
    /// <summary>
    /// 数据转换的类，将Data转换成数据
    /// </summary>
    public class GameDataTableParser : IDisposable
    {
        #region xorScale异或因子
        /// <summary>
        /// xorScale异或因子
        /// </summary>
        private byte[] xorScale = new byte[] { 45, 66, 38, 55, 23, 254, 9, 165, 90, 19, 41, 45, 201, 58, 55, 37, 254, 185, 165, 169, 19, 171 };
        #endregion

        #region 字段属性
        /// <summary>
        /// 行数
        /// </summary>
        private int m_Row = 0;

        /// <summary>
        /// 列数
        /// </summary>
        private int m_Column = 0;


        private string[] m_FieldName;
        /// <summary>
        /// 字段名称数组
        /// 所有的字段名称保存下来
        /// </summary>
        public string[] FieldName
        {
            get
            {
                return m_FieldName;
            }
        }

        /// <summary>
        /// 游戏数据
        /// </summary>
        private string[,] m_GameData;

        /// <summary>
        /// 当前行号
        /// </summary>
        private int m_CurRowNo = 3;

        /// <summary>
        /// 字段名称字典
        /// 记录字段的索引号
        /// </summary>
        private Dictionary<string, int> m_FieldNameDic;

        public bool Eof
        {
            get
            {
                return m_CurRowNo == m_Row - 1;
            }
        }

        #endregion

        #region 转到下一条
        /// <summary>
        /// 转到下一条
        /// </summary>
        public void Next()
        {
            if(Eof)
                return;
            m_CurRowNo++;
        }
        #endregion

        #region 获取字段值

        public string GetFiledValue(string filedName)
        {
            try
            {
                if (m_CurRowNo < 3 || m_CurRowNo >= m_Row)
                    return null;
                return m_GameData[m_CurRowNo, m_FieldNameDic[filedName]];
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region 释放
        /// <summary>
        /// 释放
        /// </summary>
        public void Dispose()
        {
            m_FieldNameDic.Clear();
            m_FieldNameDic = null;
            m_FieldName = null;
            m_GameData = null;
        }
        #endregion

        #region GameDataTableParser 构造函数
        public GameDataTableParser(string path)
        {
            m_FieldNameDic = new Dictionary<string, int>();
            byte[] buffer = null;

            //-------------
            //第1步：读取文件
            //-------------
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                buffer = new byte[fs.Length];
                fs.Read(buffer, 0, buffer.Length);
            }

            //-------------
            //第2步：解压缩
            //-------------
            //buffer = ZlibHelper.DecompressBytes(buffer);
            buffer = ZlibHelper.MicrosoftDecompress(buffer);

            //-------------
            //第3步：xor解密
            //-------------
            int iScaleLen = xorScale.Length;
            for(int i = 0; i < buffer.Length; i++)
            {
                buffer[i] = (byte)(buffer[i] ^ xorScale[i % iScaleLen]);
            }

            //----------------
            //第4步：解析数据到数组
            //----------------
            using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
            {
                m_Row = ms.ReadInt();
                m_Column = ms.ReadInt();

                m_GameData = new String[m_Row, m_Column];
                m_FieldName = new string[m_Column];

                for(int i = 0; i < m_Row; i++)
                {
                    for(int j = 0; j < m_Column; j++)
                    {
                        string str = ms.ReadUTF8String();

                        if(i == 0)
                        {
                            //表示读取的是字段名称
                            m_FieldName[j] = str;
                            m_FieldNameDic[str] = j;
                        }
                        else if(i > 2)
                        {
                            //读取的是内容
                            m_GameData[i,j] = str;

                        }
                    }
                }

            }

        }

        #endregion



        
    }
}
