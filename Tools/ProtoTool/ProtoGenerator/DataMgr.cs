using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace ProtoGenerator
{
    /// <summary>
    /// 协议配置数据管理器
    /// </summary>
    public class DataMgr
    {
        private DataMgr() { }

        #region 单例
        private static DataMgr instance;

        public static DataMgr Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new DataMgr();
                }
                return instance;
            }
        }

        #endregion

        private readonly List<ProtoModule> m_Modules = new List<ProtoModule>();

        public List<ProtoModule> Modules => m_Modules;

        /// <summary>
        /// 加载配置文件
        /// </summary>
        public void LoadData()
        {
            try
            {
                var path = Path.Combine(Application.StartupPath, "protocols.json");
                if (File.Exists(path))
                {
                    var loadedModules = new JavaScriptSerializer().Deserialize<List<ProtoModule>>(File.ReadAllText(path));
                    if (loadedModules != null)
                        m_Modules.AddRange(loadedModules);
                }
            }
            catch
            {
                MessageBox.Show("协议文件读取失败，将使用空项目。");
            }

        }

        /// <summary>
        /// 写入配置文件
        /// </summary>
        public void Persist()
        {
            var serializer = new JavaScriptSerializer();
            var json = FormatJson(serializer.Serialize(m_Modules));

            File.WriteAllText(
                Path.Combine(Application.StartupPath, "protocols.json"),
                json,
                new UTF8Encoding(false));
        }

        #region 格式化json文件
        private string FormatJson(string json)
        {
            var result = new StringBuilder();
            int indent = 0;
            bool inString = false;
            bool escaped = false;

            foreach (char c in json)
            {
                if (inString)
                {
                    result.Append(c);
                    if (escaped) escaped = false;
                    else if (c == '\\') escaped = true;
                    else if (c == '"') inString = false;
                    continue;
                }

                if (c == '"')
                {
                    inString = true;
                    result.Append(c);
                }
                else if (c == '{' || c == '[')
                {
                    result.Append(c).AppendLine();
                    indent++;
                    result.Append(' ', indent * 2);
                }
                else if (c == '}' || c == ']')
                {
                    result.AppendLine();
                    indent--;
                    result.Append(' ', Math.Max(0, indent * 2)).Append(c);
                }
                else if (c == ',')
                {
                    result.Append(c).AppendLine().Append(' ', indent * 2);
                }
                else if (c == ':')
                {
                    result.Append(": ");
                }
                else if (!char.IsWhiteSpace(c))
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }
        #endregion
    }
}
