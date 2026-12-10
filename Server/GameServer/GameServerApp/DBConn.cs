using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

public static class DBConn
{
    private static string m_DBGameServer;
    public static string DBGameServer
    {
        get
        {
            if (string.IsNullOrEmpty(m_DBGameServer))
            {
                m_DBGameServer = ConfigurationManager.ConnectionStrings["DBGameServer"].ConnectionString;
            }
            return m_DBGameServer;
        }
    }
}
