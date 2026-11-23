using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReadExcel
{
    public partial class FrmMain : Form
    {
        /// <summary>
        /// 异或因子
        /// </summary>
        private byte[] xorScale = new byte[] { 45, 66, 38, 55, 23, 254, 9, 165, 90, 19, 41, 45, 201, 58, 55, 37, 254, 185, 165, 169, 19, 171 };

        public FrmMain()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 窗体关闭事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        /// <summary>
        /// 选择Excel文件按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSelectExcel_Click(object sender, EventArgs e)
        {
            if(this.openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.txtFilePath.Text = "";
                foreach(string strName in this.openFileDialog.FileNames)
                {
                    this.txtFilePath.Text += strName + "\r\n";
                }
            }
        }

        /// <summary>
        /// 生成Data文件按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGenerateByte_Click(object sender, EventArgs e)
        {
            try
            {
                string[] arr = this.txtFilePath.Text.Trim().Split('\r', '\n');
                if (arr.Length > 0)
                {
                    for (int i = 0; i < arr.Length; i++)
                    {
                        ReadData(arr[i]);
                    }
                }

                MessageBox.Show("创建成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("创建失败" + ex.Message);
            }

        }

        #region 读取数据
        /// <summary>
        /// 读取数据
        /// </summary>
        /// <param name="path"></param>
        private void ReadData(string path)
        {
            if (string.IsNullOrEmpty(path)) return;

            string tableName = GetFirstSheetNameFromExcelName(path, 1);
            //使用微软的OLEDB读取Excel
            string strConn = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=" + path + ";" + "Extended Properties='Excel 8.0;HDR=NO;IMEX=1';";

            DataTable dt = null;
            
            using (OleDbConnection conn = new OleDbConnection(strConn))
            {
                //使用OleDbConnection 打开数据源
                conn.Open();
                string strExcel = "";
                OleDbDataAdapter myCommand = null;
                DataSet ds = null;
                strExcel = string.Format("select * from [{0}$]", tableName);
                myCommand = new OleDbDataAdapter(strExcel, strConn);
                ds = new DataSet();
                //将拿到的数据填充到DataSet中
                myCommand.Fill(ds, "table1");
                dt = ds.Tables[0];
                myCommand.Dispose();
            }

            CreateBytes(path, dt);
        }

        /// <summary>
        /// 获取Excel指定Sheet名称
        /// </summary>
        /// <param name="path">Excel文件路径</param>
        /// <param name="idx">Sheet索引，从1开始</param>
        /// <returns>Sheet名称</returns>
        private string GetFirstSheetNameFromExcelName(string path, int idx)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return null;

            string strConn = "Provider=Microsoft.Jet.OLEDB.4.0;" +
                             "Data Source=" + path + ";" +
                             "Extended Properties='Excel 8.0;HDR=NO;IMEX=1';";

            using (OleDbConnection conn = new OleDbConnection(strConn))
            {
                conn.Open();

                // 获取Excel所有Sheet信息
                DataTable schemaTable = conn.GetOleDbSchemaTable(
                    OleDbSchemaGuid.Tables,
                    null
                );

                if (schemaTable == null || schemaTable.Rows.Count == 0)
                    return null;

                int sheetIndex = 0;

                foreach (DataRow row in schemaTable.Rows)
                {
                    string tableName = row["TABLE_NAME"].ToString();

                    // 只处理工作表，排除命名区域等其他数据
                    if (tableName.EndsWith("$") || tableName.EndsWith("$'"))
                    {
                        sheetIndex++;

                        if (sheetIndex == idx)
                        {
                            // 去掉名称前后的单引号
                            tableName = tableName.Trim('\'');

                            // 去掉末尾的 $
                            tableName = tableName.TrimEnd('$');

                            return tableName;
                        }
                    }
                }
            }

            return null;
        }

        #endregion

        #region CreateBytes生成加密后的的文件
        /// <summary>
        /// 生成加密后的的文件
        /// </summary>
        /// <param name="path">数据路径</param>
        /// <param name="dt">数据</param>
        private void CreateBytes(string path, DataTable dt)
        {
            //数据格式行数、列数、二维数组每项的值这里不做判断，都用string存储
            string filePath = path.Substring(0, path.LastIndexOf('\\') + 1);
            string fileFullName = path.Substring(path.LastIndexOf('\\') + 1);
            string fileName = fileFullName.Substring(0, fileFullName.LastIndexOf('.'));

            byte[] buffer = null;
            using (MMOMemoryStream ms = new MMOMemoryStream())
            {
                int row = dt.Rows.Count;
                int columns = dt.Columns.Count;

                //将行列数写入数据流
                ms.WriteInt(row);
                ms.WriteInt(columns);
                for(int i = 0; i < row; i++)
                {
                    for(int j = 0; j < columns; j++)
                    {
                        //每一个单元格的数据用utf8格式，顺序写入到数据流中
                        ms.WriteUTF8String(dt.Rows[i][j].ToString().Trim());
                    }
                }
                //将数据转换成byte数组
                buffer = ms.ToArray();
            }

            //-------------
            //第1步：xor加密
            //-------------
            int iScaleLen = xorScale.Length;
            for(int i = 0; i< buffer.Length; i++)
            {
                buffer[i] = (byte)(buffer[i] ^ xorScale[i % iScaleLen]);
            }

            //-------------
            //第2步：压缩
            //-------------
            //压缩后的字节流
            //buffer = ZlibHelper.CompressBytes(buffer);
            buffer = ZlibHelper.MicrosoftCompress(buffer);

            //将数据流保存为一个扩展名为.data的文件
            FileStream fs = new FileStream(string.Format("{0}{1}", filePath, fileName + ".data"), FileMode.Create);
            fs.Write(buffer, 0, buffer.Length);
            fs.Close();


        }

        #endregion

        /// <summary>
        /// 选择Data文件按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSelectAsFile_Click(object sender, EventArgs e)
        {
            if(this.openDataFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.txtFileData.Text = "";
                string strPath = this.openDataFileDialog.FileName;

                using (GameDataTableParser parse = new GameDataTableParser(strPath))
                {
                    while (!parse.Eof)
                    {
                        StringBuilder sbr = new StringBuilder();
                        for(int i = 0; i < parse.FieldName.Length; i++)
                        {
                            sbr.AppendFormat("{0}", parse.GetFiledValue(parse.FieldName[i]));
                        }
                        this.txtFileData.Text += sbr.ToString() + "\r\n";
                        parse.Next();
                    }
                }
            }

        }

    }
}
