using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

/// <summary>
/// 网络传输Socket
/// </summary>
public class NetWorkSocket : MonoBehaviour
{
    #region 继承MonoBehaviour的单例
    private static NetWorkSocket instance;
    public static NetWorkSocket Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("NetWorkSocket");
                DontDestroyOnLoad(go);
                instance = go.GetOrCreatComponent<NetWorkSocket>();
            }
            return instance;
        }
    }
    #endregion

    #region 发送消息所需变量
    //发送消息队列
    private Queue<byte[]> m_SendQueue = new Queue<byte[]>();

    //消息队列检测委托
    private Action m_CheckSendQueue;

    //压缩数组的长度界限(>200就开始压缩)
    private const int m_CompressLen = 200;
    #endregion

    #region 接收消息所需变量
    //接收数据包的字节数组
    private byte[] m_ReceiveBuffer = new byte[1024];

    //接收数据包的缓冲数据流
    private MMOMemoryStream m_ReceiveMS = new MMOMemoryStream();

    //接收消息的队列
    private Queue<byte[]> mReceiveQueue = new Queue<byte[]>();

    private int mReceiveCount = 0;
    #endregion

    /// <summary>
    /// 客户端Socket
    /// </summary>
    private Socket m_Client;


    private void Update()
    {
        while (true)
        {
            //每帧最多取5个数据
            if (mReceiveCount <= 5)
            {
                mReceiveCount++;
                lock (mReceiveQueue)
                {
                    if (mReceiveQueue.Count > 0)
                    {
                        //得到队列中的数据包
                        byte[] buffer = mReceiveQueue.Dequeue();

                        //长度去除压缩和crc验证码的字节
                        byte[] bufferNew = new byte[buffer.Length - 3];

                        bool isCompress = false;
                        ushort crc = 0;
                        
                        using (MMOMemoryStream ms = new MMOMemoryStream(buffer))
                        {
                            //原始压缩标识
                            isCompress = ms.ReadBool();
                            //原始crc校验码
                            crc = ms.ReadUShort();
                            //bufferNew：压缩异或之后的数据
                            ms.Read(bufferNew, 0, bufferNew.Length);
                        }
                        //构建顺序: 压缩 - 异或加密 - crc校验
                        //解析顺序就是：crc校验 -异或解密 - 解压缩
                        
                        //1.获取异或数据的校验码
                        ushort newCrc = Crc16.Calculate(bufferNew);
                        if(newCrc == crc)
                        {   
                            //校验成功
                            //2.先异或(任然是压缩后的数据)
                            bufferNew = SecurityUtil.Xor(bufferNew);
                            //3.再解压缩(异或解压的顺序正好跟构建数据包相反)
                            if (isCompress)
                            {
                                bufferNew = ZlibHelper.MicrosoftDecompress(bufferNew);
                            }
                            ushort protoCode;
                            byte[] protoContent = new byte[bufferNew.Length - 2];
                            using (MMOMemoryStream ms = new MMOMemoryStream(bufferNew))
                            {
                                protoCode = ms.ReadUShort();
                                ms.Read(protoContent, 0, protoContent.Length);
                            }
                            EventDispatcher.Instance.Dispatch(protoCode, protoContent);
                        }
                        else
                        {
                            //校验失败
                            break;
                        }

                    }
                    else
                    {
                        break;
                    }
                }
            }
            else
            {
                mReceiveCount = 0;
                break;
            }
        }
    }


    private void OnDestroy()
    {
        if (m_Client != null && m_Client.Connected)
        {
            //在彻底关闭 Socket 之前，先禁用其发送和/或接收功能，确保数据能被优雅地处理完毕。
            m_Client.Shutdown(SocketShutdown.Both);
            //关闭Socket连接
            m_Client.Close();
        }
    }

    /// <summary>
    /// 链接到Socket服务器
    /// </summary>
    /// <param name="ip">服务器Ip</param>
    /// <param name="port">服务器端口号</param>
    public void Connect(string ip, int port)
    {
        //如果socket已经存在，并且处于连接中状态，直接返回
        if (m_Client != null && m_Client.Connected)
            return;

        m_Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        m_CheckSendQueue = OnCheckSendQueueCallBack;

        try
        {
            //链接服务器
            m_Client.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
            Debug.Log("链接成功");
            //开始接收消息
            ReceiveMsg();
        }
        catch (Exception ex)
        {
            Debug.Log("链接失败 : " + ex);
        }
    }

    //=====================   发送消息 ============================
    #region OnCheckSendQueueCallBack 检查队列的委托回调
    /// <summary>
    /// 检查队列的委托回调
    /// </summary>
    private void OnCheckSendQueueCallBack()
    {
        lock (m_SendQueue)
        {
            //如果队列中有数据包，则发送数据包
            if (m_SendQueue.Count > 0)
            {
                //发送数据包
                Send(m_SendQueue.Dequeue());
            }
        }
    }
    #endregion

    #region 封装数据包
    /// <summary>
    /// 构建数据包
    /// 构建顺序:压缩-异或加密-crc校验
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    private byte[] MakeData(byte[] data)
    {
        byte[] retBuffer = null;
        //获取压缩标识（数据内容长度 > 压缩限制就开始压缩数据）
        bool isCompress = data.Length > m_CompressLen ? true : false;
        //1.压缩
        if (isCompress)
        {
            data = ZlibHelper.MicrosoftCompress(data);
        }
        //2.异或(用压缩后的数据异或，[解析的时候就需要先异或来得到压缩数据，然后解压])
        data = SecurityUtil.Xor(data);
        //3.生成crc校验码(压缩后，异或后的数据生成crc校验码)
        ushort crc = Crc16.Calculate(data);
        
        using (MMOMemoryStream ms = new MMOMemoryStream())
        {
            //数据长度写入(本来的长度+ushort校验码2个字节+压缩标识1个字节)
            ms.WriteUShort((ushort)(data.Length + 3));
            //压缩标志写入
            ms.WriteBool(isCompress);
            //crc校验码写入
            ms.WriteUShort(crc);
            ms.Write(data, 0, data.Length);
            retBuffer = ms.ToArray();
        }

        return retBuffer;
    }

   
    #endregion

    #region 将消息加入队列,等待发送
    /// <summary>
    /// 发送消息
    /// </summary>
    /// <param name="buffer"></param>
    public void SendMsg(byte[] buffer)
    {
        //得到封装后的数据包
        byte[] sendBuffer = MakeData(buffer);

        //添加互斥锁
        lock (m_SendQueue)
        {
            //把数据包加入队列
            m_SendQueue.Enqueue(sendBuffer);

            //启动委托（执行委托）
            m_CheckSendQueue.BeginInvoke(null, null);

        }

    }
    #endregion

    #region 真正发送数据包到服务器
    /// <summary>
    /// 真正发送数据包到服务器
    /// </summary>
    /// <param name="buffer"></param>
    private void Send(byte[] buffer)
    {
        //开始发送数据
        m_Client.BeginSend(buffer, 0, buffer.Length, SocketFlags.None, SendCallBack, m_Client);
    }
    #endregion

    #region 发送数据包的回调
    /// <summary>
    /// 发送数据包的回调
    /// </summary>
    /// <param name="ar"></param>
    private void SendCallBack(IAsyncResult ar)
    {
        //数据包发送结束
        m_Client.EndSend(ar);

        //继续检查队列
        OnCheckSendQueueCallBack();
    }
    #endregion

    //=====================  接收消息   =======================
    #region ReceiveMsg 接收数据
    /// <summary>
    /// 接收数据
    /// </summary>
    private void ReceiveMsg()
    {
        //异步接收数据
        //第三个参数size就是所要读取数据的最大长度
        //接收到的数据会存到m_ReceiveBuffer中
        m_Client.BeginReceive(m_ReceiveBuffer, 0, m_ReceiveBuffer.Length, SocketFlags.None, ReceiveCallBack, m_Client);
    }
    #endregion

    #region ReceiveCallBack 接收数据回调
    /// <summary>
    /// 缓冲区接收数据回调
    /// </summary>
    /// <param name="ar"></param>
    private void ReceiveCallBack(IAsyncResult ar)
    {
        try
        {
            //接收到的数据长度
            //上面BeginReceive中的第三个参数size就是最大长度，这里的len不会超过那个最大长度
            int len = m_Client.EndReceive(ar);

            if (len > 0)
            {
                //已经接收到数据
                //从m_ReceiveBuffer中获取数据，写入缓冲数据流
                //把接收到的数据写入缓存数据流的尾部
                m_ReceiveMS.Position = m_ReceiveMS.Length;
                //把指定长度的字节写入数据流(全部写入)
                m_ReceiveMS.Write(m_ReceiveBuffer, 0, len);

                //如果缓存数据流的长度>2，说明至少有1个不完整的包传过来了
                //2是包头的固定长度，>2就可以读出包头的数据，就能从包头数据里面获取此包的数据长度
                if (m_ReceiveMS.Length > 2)
                {
                    //进行循环  拆分数据包
                    while (true)
                    {
                        //把数据流指针位置放在0处
                        m_ReceiveMS.Position = 0;

                        //包体的长度（读取包头，获取包体数据长度）
                        int currMsgLen = m_ReceiveMS.ReadUShort();
                        //总包长度 = 包头长度+包体长度
                        int currFullMsgLen = 2 + currMsgLen;
                        //如果数据流的长度>=整包的长度  说明至少收到了一个完整包
                        if (m_ReceiveMS.Length >= currFullMsgLen)
                        {
                            //至少收到一个完整包

                            //定义包体的byte[]数组
                            byte[] buffer = new byte[currMsgLen];

                            //把数据流指针放到2，也就是包体的位置
                            m_ReceiveMS.Position = 2;

                            //把包体读到byte[]数组 (将m_ReceiveMS中当前包体长度的数据，写入buffer中,
                            //                      写入之后buffer中就是当前包体的所有数据)
                            m_ReceiveMS.Read(buffer, 0, currMsgLen);

                            lock (mReceiveQueue)
                            {
                                //将读取到的数据包，放到接收队列中
                                mReceiveQueue.Enqueue(buffer);
                            }

                            //====  处理剩余字节数组    ====
                            //剩余字节长度
                            int remainLen = (int)m_ReceiveMS.Length - currFullMsgLen;
                            if (remainLen > 0)
                            {
                                // ======  将剩余的数据从数据流里面读取出来，存储在临时的remainBuffer中
                                //将指针放到第一个包的尾部（就是后面包的开头）
                                m_ReceiveMS.Position = currFullMsgLen;
                                //定义剩余字节数组
                                byte[] remainBuffer = new byte[remainLen];
                                //将剩余的数据流写入到remainBuffer中
                                m_ReceiveMS.Read(remainBuffer, 0, remainLen);
                                //===========

                                //===== 将数据流清空，然后将剩余的数据重新写入到数据流中，
                                //=====这样数据流中的数据就只剩下没有读取的数据了
                                //清空数据流
                                m_ReceiveMS.Position = 0;
                                m_ReceiveMS.SetLength(0);
                                //将剩余的byte数组重新写入数据流
                                m_ReceiveMS.Write(remainBuffer, 0, remainLen);
                                //===========
                                remainBuffer = null;

                            }
                            else
                            {
                                //没有剩余字节
                                //清空数据流
                                m_ReceiveMS.Position = 0;
                                m_ReceiveMS.SetLength(0);
                                break;
                            }

                        }
                        else
                        {
                            //还没有收到完整包
                            break;

                        }
                    }
                }
                //进行下一次接收数据包(再次接收到数据包，才会再次进入CallBack)
                ReceiveMsg();
                Debug.Log("进行下一次接收数据包");
            }
            else
            {

                //因为BeginReceive的第一个参数接收的最大长度不是0。
                //所以正常的业务数据传输过程中，EndReceive 不会返回 0；
                //返回 0 只会在对端正常关闭了发送方向（即调用了 Shutdown(Send) 或正常 Close）时出现。

                //表示客户端断开连接了
                Debug.Log(string.Format("服务器端{0}断开连接", m_Client.RemoteEndPoint.ToString()));


            }
        }
        catch (Exception ex)
        {
            //如果客户端异常断开连接，比如客户端崩溃
            //这里就会爆异常，所以需要处理
            Debug.Log(string.Format("服务器端异常{0}断开连接", m_Client.RemoteEndPoint.ToString()));

        }


    }
    #endregion
}
