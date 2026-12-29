using GameServerApp.Controller;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace GameServerApp
{
    class Program
    {
        //服务器ip地址，后续是需要配置在配置文件中
        private static string m_ServerIp = "127.0.0.1";
        //服务器端口号
        private static int m_Port = 7238;

        private static Socket m_ServerSocket;

        static void Main(string[] args)
        {
            //初始化所有控制器
            InitAllController();

            //ServerSocket
            //实例化一个Socket
            m_ServerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            //向操作系统申请一个可用的ip端口用来通信
            m_ServerSocket.Bind(new IPEndPoint(IPAddress.Parse(m_ServerIp), m_Port));
            //设置最多3000个排队连接请求
            m_ServerSocket.Listen(3000);
            Console.WriteLine("启动监听{0}成功", m_ServerSocket.LocalEndPoint.ToString());

            //定义一个线程并开启(这个线程启动是为了监听客户端连接)
            Thread mThread = new Thread(ListenClientCallBack);
            mThread.Start();
            //Console.WriteLine(DBConn.DBGameServer);
            //TestDB();
            Console.ReadLine();
        }

        #region 数据库操作测试
        private async static void TestDB()
        {
            RoleEntity roleEntity = new RoleEntity();
            roleEntity.Id = 5;
            roleEntity.JobId = 1;
            roleEntity.NickName = "Lucy777";
            roleEntity.Status = false;
            roleEntity.UpdateTime = DateTime.Now;

            //数据库增删改查
            //await RoleDBModel.Instance.InsertAsync(roleEntity);
            //await RoleDBModel.Instance.DeleteAsync(3);
            await RoleDBModel.Instance.UpdateAsync(roleEntity);
            //await RoleDBModel.Instance.UpdateFieldsAsync(roleEntity, nameof(RoleEntity.NickName), nameof(RoleEntity.Status),nameof(RoleEntity.UpdateTime));
            //List<RoleEntity> roleList = await RoleDBModel.Instance.GetAllAsync();
            //RoleEntity role = await RoleDBModel.Instance.GetByIdAsync(1);

            //Console.WriteLine(roleList.Count);
        }
        #endregion

        #region 初始化控制器
        /// <summary>
        /// 初始化所有控制器
        /// </summary>
        private static void InitAllController()
        {
            RoleController.Instance.Init();
        }
        #endregion

        /// <summary>
        /// 监听客户端连接
        /// 
        /// </summary>
        private static void ListenClientCallBack()
        {
            while (true)
            {
                //Socket对象
                //接受客户端请求
                Socket socket = m_ServerSocket.Accept();

                //LocalEndPoint 本地服务器ip地址
                //RemoteEndPoint 远程客户端ip地址 
                //在命令提示符窗口中打印的，编辑器中的输出窗口不会有打印数据
                //Console.WriteLine("链接的服务器地址{0}", socket.LocalEndPoint.ToString());
                Console.WriteLine("客户端连接成功：链接的客户端地址 {0}", socket.RemoteEndPoint.ToString());
                //在输出窗口打印的
                //Debug.WriteLine("客户端{0}已经连接", m_ServerSocket.LocalEndPoint.ToString());

                //一个角色相当于一个客户端
                Role role = new Role();
                ClientSocket clientSocket = new ClientSocket(socket, role);

                //将角色添加到角色管理器
                RoleMgr.Instance.AllRoles.Add(role);
            }
        }
    }
}
