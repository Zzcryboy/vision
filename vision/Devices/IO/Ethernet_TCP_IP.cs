using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace vision
{
    class Ethernet_TCP_IP
    {
        /*private static Ethernet_TCP_IP _instance = null;
        public static Ethernet_TCP_IP GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Ethernet_TCP_IP();
                }
                return _instance;
            }
        }*/

        public bool connection { get; set; }

        Socket Sever_Socket;
        Socket socket;
        int client_count, client_count_last;
        string ethernet_receive_data = "";
        Thread thread_ethernet, thread;

        byte[] arrRecvmsg = new byte[1024];

        Dictionary<string, Socket> ClientConnectionItems = new Dictionary<string, Socket> { };       //定义一个集合，存储客户端信息

        public bool open_socket(int ethernet_mode, string ip_address, int port)
        {
            bool flag = false;

            try
            {

                if (ethernet_mode == 0)   //客户端
                {
                    IPAddress ip = IPAddress.Parse(ip_address);
                    socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                    try
                    {
                        socket.Connect(ip, port);

                        socket.SendTimeout = 1000;
                        socket.ReceiveTimeout = 100;

                        flag = true;
                    }
                    catch (System.Exception ex)
                    {
                        //连接失败
                        flag = false;
                    }

                }
                else   //服务器
                {

                    if (Sever_Socket != null) Sever_Socket.Close();

                    IPAddress ip = IPAddress.Any;  // 侦听所有网络客户接口的客活动
                    Sever_Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);//使用指定的地址簇协议、套接字类型和通信协议
                    IPEndPoint endPoint = new IPEndPoint(ip, port);
                    Sever_Socket.Bind(new IPEndPoint(ip, port)); //绑定IP地址和端口号
                    Sever_Socket.Listen(10);   //设定最多有10个排队连接请求

                    //socket = Sever_Socket.Accept();
                    //socket.SendTimeout = 1000;

    
                    /*************************连接多客户端使用*****************************************/
                    thread_ethernet = new Thread(new ThreadStart(WatchConnecting));
                    thread_ethernet.IsBackground = true;
                    thread_ethernet.Start();

                    flag = true;
                }


            }
            catch (System.Exception ex)
            {
                flag = false;
            }

            return flag;

        }


        /// <summary>
        /// 返回值：-1:没有客户端连接中  0：不需要改变状态  N：当前连接的客户端数量
        /// </summary>
        /// <returns></returns>
        public int get_ethernet_client_count()
        {
            if (client_count == 0)
            {
                client_count_last = -1;
                return -1;
            }

            if (client_count != client_count_last)
            {

                client_count_last = client_count;

                return client_count;

            }


            return 0;
        }
        public void close_socket()
        {
            try
            {
                if (socket != null) socket.Close();
                if (Sever_Socket != null) Sever_Socket.Close();

            }
            catch (System.Exception ex)
            {

            }
        }

        public bool read_socket(int ethernet_mode,ref string in_str)
        {
            bool flag = true;

            try
            {
                in_str = "";

                if (ethernet_mode == 0)
                {
                    //客户端
                    try
                    {
                        //int length = socket.Receive(arrRecvmsg);
                        //in_str = Encoding.UTF8.GetString(arrRecvmsg, 0, length);
                        //if (length == 0) flag = false;

                        //2024-2-3 增加支持中文
                        int length = socket.Receive(arrRecvmsg);
                        if (length > 0)
                        {
                            //可接收中文的写法
                            in_str = Encoding.Default.GetString(arrRecvmsg, 0, length);
                        }
                        else flag = false;

                    }
                    catch (SocketException ex)
                    {
                        if (ex.SocketErrorCode == SocketError.TimedOut) flag = true;
                        else flag = false;

                    }
                }
                else
                {
                    //服务器
                    in_str = ethernet_receive_data;
                    ethernet_receive_data = "";
                }

            }
            catch (System.Exception ex)
            {
                if (((System.Net.Sockets.SocketException)ex).ErrorCode == 10054)
                {
                    socket.Close();
                    Sever_Socket.Close();
                    flag = false;
                }
            }

            return flag;
        }

        public void send_socket(int ethernet_mode, string send_data)
        {
            try
            {
                if (ethernet_mode == 0)
                {
                    //2024-2-3 增加支持中文
                    byte[] buffer = Encoding.Default.GetBytes(send_data);
                    int bytesSent = socket.Send(buffer);

                    //byte[] send = Encoding.ASCII.GetBytes(send_data);
                    //socket.Send(send);
                }
                else
                {
                    //向所有客户端发送消息
                    if (ClientConnectionItems.Count > 0)
                    {
                        byte[] send;
                        foreach (var socketTemp in ClientConnectionItems)
                        {
                            send = Encoding.Default.GetBytes(send_data);
                            socketTemp.Value.Send(send);

                            //send = Encoding.ASCII.GetBytes(send_data);
                            //socketTemp.Value.Send(send);
                        }
                    }
                }


            }
            catch (System.Exception ex)
            {

            }

        }

        //监控客户端连接
        private void WatchConnecting()
        {
            Socket connection = null;

            while (true)   //相机1已拍照
            {
                try
                {
                    connection = Sever_Socket.Accept();
                }
                catch (Exception ex)
                {
                    //提示套接字监听异常     
                    break;
                }

                //客户端网络结点号  
                string remoteEndPoint = connection.RemoteEndPoint.ToString();

                //添加客户端信息  
                ClientConnectionItems.Add(remoteEndPoint, connection);

                client_count++;

                //获取客户端的IP和端口号  
                IPAddress clientIP = (connection.RemoteEndPoint as IPEndPoint).Address;
                int clientPort = (connection.RemoteEndPoint as IPEndPoint).Port;

                //让客户显示"连接成功的"的信息  
                //string sendmsg = "[" + "local_IP：" + clientIP + " local_port：" + clientPort.ToString() + " connection success！]";
                //byte[] send = Encoding.ASCII.GetBytes(sendmsg);
                //connection.Send(send);

                //创建一个通信线程
                ParameterizedThreadStart pts = new ParameterizedThreadStart(recv);
                thread = new Thread(pts);
                thread.IsBackground = true;//设置为后台线程，随着主线程退出而退出   

                //启动线程   
                thread.Start(connection);
                Thread.Sleep(50);

            }

            return;
        }
        
        private void reduce_client(Socket socketServer)
        {
            try
            {
              string  remove_str = socketServer.RemoteEndPoint.ToString();

                socketServer.Close();
                if (client_count > 0)
                {
                    client_count--;
                    ClientConnectionItems.Remove(remove_str);
                }
            }
            catch (Exception)
            {

  
            }
        }

        private void recv(object socketclientpara)
        {
            string remove_str = "";
            Socket socketServer = socketclientpara as Socket;

            socketServer.ReceiveTimeout = 1000;

            int length = 0;

            //创建一个内存缓冲区 其大小为1024*1024字节  即1M   
            byte[] arrServerRecMsg = new byte[1024 * 1024];

            while (true)
            {
                try
                {
                    if (socketServer.Connected)
                    {

                        try
                        {
                            length = socketServer.Receive(arrServerRecMsg);

                            //将机器接受到的字节数组转换为人可以读懂的字符串   
                            //ethernet_receive_data = Encoding.UTF8.GetString(arrServerRecMsg, 0, length);
                            ethernet_receive_data = Encoding.Default.GetString(arrServerRecMsg, 0, length);

                            if (socketServer.Poll(10, SelectMode.SelectRead)) reduce_client(socketServer);
                        }
                        catch (Exception ex)
                        {
                            if (((System.Net.Sockets.SocketException)ex).ErrorCode == 10054)
                            {
                                reduce_client(socketServer);
                                break;
                            }
                        }
                      



                    }
                }
                catch (Exception ex)
                {


                    break;
                }

                Thread.Sleep(50);

            }
        }


    }
}
