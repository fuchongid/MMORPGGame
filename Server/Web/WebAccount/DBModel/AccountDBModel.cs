using MySqlConnector;
using System.Data;
using System.Diagnostics;
using WebAccount.Entity;

namespace WebAccount.DBModel
{
    public class AccountDBModel
    {
        #region 单例
        //锁
        private static readonly object lock_object = new object();
        private static AccountDBModel? _instance;
        public static AccountDBModel Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (lock_object)
                    {
                        if (_instance == null)
                        {
                            _instance = new AccountDBModel();
                        }
                    }
                }
                return _instance;
            }
        }
        #endregion

        private string ConnStr = "Server = 127.0.0.1; Port = 3306; Database = mmo_db_account; User = root; Password = 123456;";

        #region 查询实体数据Get
        /// <summary>
        /// 查询实体数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AccountEntity Get(int id)
        {
            //建立数据库连接
            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                //打开数据库
                conn.Open();
                //创建执行对象
                MySqlCommand cmd = conn.CreateCommand();
                //设置方式为使用存储过程
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                //指定存储过程名
                cmd.CommandText = "Account_Get";

                cmd.Parameters.Add(new MySqlParameter("p_id", id));
                //MySqlDataReader dr = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection)
                //这里使用using使用结束会自动关闭。就不用System.Data.CommandBehavior.CloseConnection参数了，避免语义混淆
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    //判断是否有数据
                    if (dr.HasRows && dr.Read())
                    {
                        AccountEntity entity = new AccountEntity();
                        entity.Id = dr["Id"] is DBNull ? 0 : Convert.ToInt32(dr["Id"]);
                        entity.UserName = dr["UserName"] is DBNull ? string.Empty : Convert.ToString(dr["UserName"]);
                        entity.Pwd = dr["Pwd"] is DBNull ? string.Empty : Convert.ToString(dr["Pwd"]);
                        entity.YuanBao = dr["YuanBao"] is DBNull ? 0 : Convert.ToInt32(dr["YuanBao"]);
                        entity.LastServerId = dr["LastServerId"] is DBNull ? 0 : Convert.ToInt32(dr["LastServerId"]);
                        entity.LastServerName = dr["LastServerName"] is DBNull ? string.Empty : Convert.ToString(dr["LastServerName"]);
                        entity.CreateTime = dr["CreateTime"] is DBNull ? DateTime.MinValue : Convert.ToDateTime(dr["CreateTime"]);
                        entity.UpdateTime = dr["UpdateTime"] is DBNull ? DateTime.MinValue : Convert.ToDateTime(dr["UpdateTime"]);
                        return entity;
                    }

                }

            }

            return null;
        }
        #endregion

        public int Rigister(string userName, string pwd)
        {
            int userId = -1;
            //建立数据库连接
            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                //打开数据库
                conn.Open();
                //创建执行对象
                MySqlCommand cmd = conn.CreateCommand();
                //设置方式为使用存储过程
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                //指定存储过程名
                cmd.CommandText = "Account_Register";

                cmd.Parameters.Add(new MySqlParameter("p_UserName", userName));
                cmd.Parameters.Add(new MySqlParameter("p_Pwd", pwd));

                MySqlParameter outId = new MySqlParameter("p_NewId", MySqlDbType.Int32);
                outId.Direction = ParameterDirection.Output; // 告诉 C# 这是输出参数
                cmd.Parameters.Add(outId);
                cmd.ExecuteNonQuery();
                if (outId.Value != DBNull.Value && outId.Value != null)
                {
                    userId = Convert.ToInt32(outId.Value);
                }
            }

            return userId;
        }
    }
}
