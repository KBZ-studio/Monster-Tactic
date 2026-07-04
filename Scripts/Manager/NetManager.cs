using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using UnityEngine;



public enum NetEvent//网络事件枚举
{
    NoEvent,//用于代替null
    ListenSuccess,//成功开启服务器
    NewClient,//新的端口连接服务器
    ClientClose,//有端口断开连接
    ServerClose,//服务器关闭
    ClientOvermuch,//连接端口过多
    Timer,//服务器时间事件
    ConnectSuccess,//成功连接服务器
    ConnectFail,//连接服务器失败
    ConnectClose//断开与服务器的连接
}
public static class NetManager
{
    public static string print;//系统提示信息
    public static bool isServer = false;//当前端口是否已用作服务端
    public static bool isClient = false;//当前端口是否已用作客户端
    public static int maxMessageFire = 10;//每一次Update处理的msgList中的协议类对象的数量上限
    public static int maxEventFire = 15;//每一次Update处理的eventList中的协议类对象的数量上限
    public static int MaxGuest
    {
        get
        {
            if(isServer||isClient)
            { return ServerManager.maxClient; }
            else if(P2PManager.curLobID!=0)
            { return P2PManager.maxMember - 1; }
            else
            { return 0; }
        }
        set
        {
            if (isServer || isClient)
            { ServerManager.maxClient = value; }
            else if (P2PManager.curLobID != 0)
            { P2PManager.maxMember = value + 1; }
        }
    }//除了自己以外的玩家上限
    public static long pingInterval = 30;//心跳间隔
    public static bool isNoDelay = true;//是否提高网络实时性并增大流量消耗
    public static List<KeyValuePair<ClientState, MsgBase>> msgList;//解析收到的数据之后，得到的协议类对象存储到该列表中待处理
    public static int msgCount;//用于表示msgList的长度。声明该变量是为了减少程序阻塞
    public static List<KeyValuePair<ClientState, NetEvent>> eventList;//避免其他线程操作Unity组件引发BUG
    public static Dictionary<ulong, Player> PlayerDic
    {
        get
        {
            if(isClient)
            { return ClientManager.playerDic; }
            else if(P2PManager.curLobID!=0)
            { return P2PManager.playerDic; }
            else
            { return null; }
        }
    }
    public static int tcpPort = 9995;
    public static int udpPort = 9999;
    public static UdpClient udpClient;
    public static void AddPrint(string text)//添加新的提示消息
    {
        print = text + "\n" + print;
    }
    public static void AddPrintT(string text)//添加新的提示消息并附带时间点
    {
        string time = DateTime.Now.ToString("HH:mm:ss.fff");
        print = $"{text} {time}\n{print}";
    }
    public static bool CheckName(string name)//判断名字是否合法
    {
        return CheckLength(name, 6);//名字长度不能大于6
    }
    public static bool CheckLength(string str,int limit)
    {
        return str.Length <= limit;
    }
    public static void InitUdp(int port)
    {
        udpClient = new UdpClient(port);
        udpClient.EnableBroadcast = true;//设置为可发送广播
    }
    public static IPAddress CalBroadIP(string ipStr)//计算广播IP
    {
        string[] nodes = ipStr.Split('.');
        int node1 = int.Parse(nodes[0]);//本机IP的第1节
        int node2 = int.Parse(nodes[1]);
        int node3 = int.Parse(nodes[2]);
        string broIpStr = node1 + ".";//广播IP
        if (node1 > 0 && node1 <= 127)//A类IP
        {
            broIpStr += "255.255.255";
        }
        else if (node1 > 127 && node1 <= 191)//B类IP
        {
            broIpStr += node2 + ".255.255";
        }
        else if (node1 > 191 && node1 <= 223)//C类IP
        {
            broIpStr += node2 + "." + node3 + ".255";
        }
        else
        { NetManager.AddPrint("IP abnorm"); return IPAddress.Broadcast; }
        return IPAddress.Parse(broIpStr);
    }
}
public static class ServerManager
{
    public static bool toClose;//服务端是否正要关闭
    public static Socket listenfd;//服务端用于监听的Socket
    public static Dictionary<Socket, ClientState> clients;//已连接的客户端列表
    static List<Socket> checkRead = new List<Socket>();//用于Select方法的列表
    public delegate void EventListener(ClientState cs);//用于传递网络事件对应的回调函数
    public delegate void MsgListener(ClientState cs, MsgBase msgBase);//用于传递消息协议对应的回调函数
    private static Dictionary<NetEvent, EventListener> EventListeners = new Dictionary<NetEvent, EventListener>();//将网络事件和对应回调函数配对保存
    private static Dictionary<string, MsgListener> MsgListeners = new Dictionary<string, MsgListener>();//将具体协议名和对应回调函数配对保存
    public static int maxClient = 20;//最大客户端数
    public static void StartLoop()
    {
        try
        {
            if (NetManager.isClient)
                return;
            listenfd = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPAddress ipAdr = IPAddress.Parse("0.0.0.0");//本机的任意IP地址
            EndPoint ipEp = new IPEndPoint(ipAdr, NetManager.tcpPort);
            listenfd.Bind(ipEp);
            listenfd.Listen(0);
            NetManager.msgList = new List<KeyValuePair<ClientState, MsgBase>>();
            NetManager.msgCount = 0;
            NetManager.eventList = new List<KeyValuePair<ClientState, NetEvent>>();
            clients = new Dictionary<Socket, ClientState>();
            if (NetManager.isNoDelay)
            { listenfd.NoDelay = true; }
            else
            { listenfd.NoDelay = false; }
            NetManager.isServer = true;
            toClose = false;
            NetManager.AddPrint("server is started");
        }
        catch (SocketException e)
        {
            NetManager.AddPrint(e.ToString());
        }
        lock (NetManager.eventList)
        {
            NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.ListenSuccess));
        }
        Thread t1 = new Thread(ListenLoop);
        t1.Start();
    }
    private static void ListenLoop()//监听循环
    {
        while (true)
        {
            if (toClose)
            {
                lock (NetManager.eventList)
                {
                    NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.ServerClose));
                }
                Thread.Sleep(500);//留一点时间给Update处理事件
                foreach (ClientState cs in clients.Values)
                {
                    cs.socket.Close();//为了避免修改clients列表造成的异常，此处直接关闭Socket
                }
                listenfd.Close();
                NetManager.isServer = false;
                return;
            }
            ResetCheckRead();//刷新checkRead列表
            Socket.Select(checkRead, null, null, 1000);
            for (int i = checkRead.Count - 1; i >= 0; i--)
            {
                Socket s = checkRead[i];
                if (s == listenfd)
                { ReadListenfd(s); }
                else
                { ReadClientfd(s); }
            }
            lock (NetManager.eventList)
            {
                NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.Timer));
            }
        }
    }
    public static void Update()//供游戏逻辑类中的Update方法调用
    {
        MsgUpdate();
        EventUpdate();
    }
    public static void MsgUpdate()//每帧处理msgList中的协议对象
    {
        if (NetManager.msgCount == 0)
            return;
        for (int i = 0; i < NetManager.maxMessageFire; i++)
        {
            MsgBase msgBase = null;
            ClientState cs = null;
            lock (NetManager.msgList)
            {
                if (NetManager.msgList.Count > 0)
                {
                    msgBase = NetManager.msgList[0].Value;
                    cs = NetManager.msgList[0].Key;
                    NetManager.msgList.RemoveAt(0);
                    NetManager.msgCount--;
                }
            }
            if (msgBase != null)
            { FireMsg(cs, msgBase.protoName, msgBase); }
            else
            { break; }
        }
    }
    public static void EventUpdate()//每帧处理eventList中的协议对象
    {
        if (NetManager.eventList.Count == 0)
            return;
        for (int i = 0; i < NetManager.maxEventFire; i++)
        {
            NetEvent netEvent = NetEvent.NoEvent;
            ClientState cs = null;
            lock (NetManager.eventList)
            {
                if (NetManager.eventList.Count > 0)
                {
                    netEvent = NetManager.eventList[0].Value;
                    cs = NetManager.eventList[0].Key;
                    NetManager.eventList.RemoveAt(0);
                }
            }
            if (netEvent != NetEvent.NoEvent)
            { FireEvent(cs, netEvent); }
            else
            { break; }
        }
    }
    public static void ResetCheckRead()//刷新checkRead
    {
        checkRead.Clear();
        checkRead.Add(listenfd);
        foreach (ClientState s in clients.Values)
        {
            checkRead.Add(s.socket);
        }
    }
    public static void ReadListenfd(Socket listenfd)
    {
        if (clients.Count >= maxClient)
        {
            NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.ClientOvermuch));
            listenfd.Accept().Close();//直接断开多出来的那个连接
            return;
        }
        try//接收新的客户端连接
        {
            Socket clientfd = listenfd.Accept();
            NetManager.AddPrint("accept:" + clientfd.RemoteEndPoint.ToString());
            ClientState cs = new ClientState();
            cs.socket = clientfd;
            cs.lastPingTime = GetTimeStamp();
            clients.Add(clientfd, cs);
            lock (NetManager.eventList)
            {
                NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(cs, NetEvent.NewClient));
            }
        }
        catch (SocketException ex)
        {
            NetManager.AddPrint("accept fail," + ex.ToString());
        }
    }
    public static void ReadClientfd(Socket clientfd)
    {
        ClientState cs = null;
        try
        {
            cs = clients[clientfd];//这一步可能会因为踢人而发生异常，所以放在try中
        }
        catch (Exception e)
        {
            //NetManager.AddPrint(e.ToString());
            return;
        }
        ByteArray readBuff = cs.readBuff;
        int count = 0;//接收到的数据长度
        if (readBuff.remain <= 0)//如果缓存区剩余空间为0，可能是因为之前收到的数据没有处理而滞留在缓存区
        {
            readBuff.MoveBytes();
            if (readBuff.remain <= 0)//处理数据并调用MoveBytes方法之后，如果剩余空间还是为0，说明上次接收到的数据不完整且占满了空间
            {
                NetManager.AddPrint("receive fail,maybe msgLength>buff capacity");
                Close(cs);
                return;
            }
        }
        try
        {
            count = clientfd.Receive(readBuff.bytes, readBuff.writeIdx, readBuff.remain, 0);
        }
        catch (SocketException ex)
        {
            NetManager.AddPrint("receive socketException," + ex.ToString());
            FastClose(cs);
            return;
        }
        if (count <= 0)//接收到0个数据时，说明对面关闭了连接
        {
            FastClose(cs);
            return;
        }
        readBuff.writeIdx += count;
        OnReceiveData(cs);
        readBuff.CheckAndMoveBytes();
    }
    public static void OnReceiveData(ClientState cs)
    {
        ByteArray readBuff = cs.readBuff;
        byte[] bytes = readBuff.bytes;
        if (readBuff.dataLength <= 2)//如果包头不完整
            return;
        int readIdx = readBuff.readIdx;
        Int16 bodyLength = (Int16)((bytes[readIdx + 1] << 8) | bytes[readIdx]);//手动提取包头
        if (readBuff.dataLength < bodyLength + 2)//如果数据未达到包头规定长度
            return;
        readBuff.readIdx += 2;//更新接收缓存区的读取位置
        int nameCount = 0;//协议名及对应包头所占的长度
        string protoName = MsgBase.DecodeName(readBuff.bytes, readBuff.readIdx, out nameCount);//获取协议名
        if (protoName == "")//如果协议名为空
        {
            NetManager.AddPrint("OnReceiveData MsgBase.DecodeName fail");
            Close(cs);
            return;
        }
        readBuff.readIdx += nameCount;//更新接收缓存区的读取位置
        int bodyCount = bodyLength - nameCount;//协议内容的长度
        //NetManager.AddPrint("debugBody" + bodyCount);
        MsgBase msgBase = MsgBase.Decode(protoName, readBuff.bytes, readBuff.readIdx, bodyCount);//将协议内容还原为协议对象
        readBuff.readIdx += bodyCount;//更新接收缓存区的读取位置
        readBuff.CheckAndMoveBytes();//为接收缓存区释放空间
        KeyValuePair<ClientState, MsgBase> pair = new KeyValuePair<ClientState, MsgBase>(cs, msgBase);
        lock (NetManager.msgList)
        { NetManager.msgList.Add(pair); }
        NetManager.msgCount++;
        if (readBuff.dataLength > 2)//如果缓存区内还存有下一条数据
        { OnReceiveData(cs); }
        if (readBuff.remain < 100)//如果剩余空间太小
        {
            readBuff.MoveBytes();
            readBuff.ReSize(readBuff.dataLength * 2);
        }
    }
    public static void Send(ClientState cs, MsgBase msg)
    {
        if (cs == null)
            return;
        if (!cs.socket.Connected)
            return;
        byte[] nameBytes = MsgBase.EncodeName(msg);//将协议名转换为数据，并添加对应包头
        byte[] bodyBytes = MsgBase.Encode(msg);//将协议对象转换为数据
        int len = nameBytes.Length + bodyBytes.Length;//真包头
        byte[] sendBytes = new byte[2 + len];
        //以小端模式手动组装真包头
        sendBytes[0] = (byte)(len % 256);
        sendBytes[1] = (byte)(len / 256);
        Array.Copy(nameBytes, 0, sendBytes, 2, nameBytes.Length);//拼接协议名相关数据
        Array.Copy(bodyBytes, 0, sendBytes, 2 + nameBytes.Length, bodyBytes.Length);//拼接协议对象相关数据
        ByteArray ba = new ByteArray(sendBytes);
        int count = 0;//发送队列中的数据条数
        lock (cs.writeQueue)
        {
            cs.writeQueue.Enqueue(ba);//添加到发送列表
            count = cs.writeQueue.Count;
        }
        if (count == 1)
        {
            try
            {
                cs.socket.BeginSend(sendBytes, 0, sendBytes.Length, 0, SendCallback, cs);//发送数据直到队列清空为止
            }
            catch (SocketException ex)
            {
                FastClose(cs);
                NetManager.AddPrint("socket close on BeginSend," + ex.ToString());
            }
        }
    }
    public static void SendCallback(IAsyncResult ar)
    {
        ClientState cs = (ClientState)ar.AsyncState;
        if (cs.socket == null || !cs.socket.Connected)
            return;
        int count = cs.socket.EndSend(ar);
        ByteArray ba;
        lock (cs.writeQueue)
        {
            ba = cs.writeQueue.Peek();
        }
        ba.readIdx += count;
        if (ba.dataLength == 0)//如果队列中第一条数据已发送完毕
        {
            lock (cs.writeQueue)
            {
                cs.writeQueue.Dequeue();//移除发送完的数据
                if (cs.writeQueue.Count > 0)
                { ba = cs.writeQueue.Peek(); }
            }
        }
        if (cs.writeQueue.Count > 0)//如果队列中还有数据
        {
            try
            {
                cs.socket.BeginSend(ba.bytes, ba.readIdx, ba.dataLength, 0, SendCallback, cs);//接着发，直到队列没有数据为止
            }
            catch (SocketException ex)
            {
                FastClose(cs);
                NetManager.AddPrint("socket close on BeginSend," + ex.ToString());
            }
        }
        else if (cs.isClosing)//如果队列为空，且isClosing为true
        {
            FastClose(cs);
        }
    }
    public static void Close(ClientState cs)//完整的断开连接
    {
        if (cs.writeQueue.Count > 0)//如果发送队列中还有数据没发完
        { cs.isClosing = true; }//发送队列全部发完之后自动断开连接
        else
        { FastClose(cs); }
    }
    public static void FastClose(ClientState cs)//快捷的断开连接
    {
        clients.Remove(cs.socket); //从连接列表中移除
        lock (NetManager.eventList)
        {
            NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(cs, NetEvent.ClientClose));
        }
        if (cs.socket == null || !cs.socket.Connected)
            return;
        cs.socket.Close();
    }
    public static void AddEventListener(NetEvent netEvent, EventListener listener)//为网络事件添加回调函数
    {
        if (EventListeners.ContainsKey(netEvent))
        { EventListeners[netEvent] += listener; }
        else
        { EventListeners[netEvent] = listener; }
    }
    public static void RemoveEventListener(NetEvent netEvent, EventListener listener)//移除网络事件的回调函数
    {
        if (EventListeners.ContainsKey(netEvent))
        {
            EventListeners[netEvent] -= listener;
            if (EventListeners[netEvent] == null)
            { EventListeners.Remove(netEvent); }
        }
    }
    public static void AddMsgListener(string msgName, MsgListener listener)//为消息协议添加回调函数
    {
        if (MsgListeners.ContainsKey(msgName))
        { MsgListeners[msgName] += listener; }
        else
        { MsgListeners[msgName] = listener; }
    }
    public static void RemoveMsgListener(string msgName, MsgListener listener)//移除消息协议的回调函数
    {
        if (MsgListeners.ContainsKey(msgName))
        {
            MsgListeners[msgName] -= listener;
            if (MsgListeners[msgName] == null)
            { MsgListeners.Remove(msgName); }
        }
    }
    private static void FireEvent(ClientState cs, NetEvent netEvent)//调用事件对应的回调函数
    {
        if (EventListeners.ContainsKey(netEvent))
        {
            EventListeners[netEvent](cs);
        }
    }
    private static void FireMsg(ClientState cs, string msgName, MsgBase msgBase)//调用协议名对应的回调函数
    {
        if (MsgListeners.ContainsKey(msgName))
        { MsgListeners[msgName](cs, msgBase); }
    }
    public static long GetTimeStamp()//获取当前时间点
    {
        TimeSpan ts = DateTime.UtcNow - new DateTime(2008, 1, 1, 0, 0, 0, 0);//距离2008年初所经过的时间
        return Convert.ToInt64(ts.TotalSeconds);
    }
    public static void CheckPing()
    {
        long timeNow = GetTimeStamp();
        foreach (ClientState cs in clients.Values)
        {
            if (timeNow - cs.lastPingTime > NetManager.pingInterval * 4)
            {
                NetManager.AddPrint("ping close" + cs.socket.RemoteEndPoint.ToString());
                FastClose(cs);
                return;//中断方法防止遍历发生异常
            }
        }
    }
    public static void UdpLoop()//服务端的Udp线程方法
    {
        if (NetManager.udpClient.Client == null)
        { NetManager.AddPrint("UdpClientNull"); return; }
        IPEndPoint remotePoint = new IPEndPoint(IPAddress.Any, NetManager.udpPort);
        while (GameManager.isServerSec)
        {
            byte[] data = NetManager.udpClient.Receive(ref remotePoint);
            string mes = Encoding.UTF8.GetString(data);
            //NetManager.AddPrint("1mes" + mes);
            if (mes != GameManager.version.ToString())
            { continue; }
            if (clients.Count >= maxClient)
            { continue; }
            byte[] data2 = Encoding.UTF8.GetBytes(NetManager.tcpPort.ToString());
            NetManager.udpClient.Send(data2, data2.Length, remotePoint);
        }
    }
}
public static class ClientManager
{
    static Socket socket;//用于与服务端通信的Socket
    static ByteArray readBuff;//用于接收数据
    static Queue<ByteArray> writeQueue;//用于存储即将发送的数据
    public delegate void EventListener();//用于传递网络事件对应的回调函数
    public delegate void MsgListener(MsgBase msgBase);//用于传递消息协议对应的回调函数
    private static Dictionary<NetEvent, EventListener> eventListeners = new Dictionary<NetEvent, EventListener>();//将网络事件和对应回调函数配对保存
    private static Dictionary<string, MsgListener> msgListeners = new Dictionary<string, MsgListener>();//将具体协议名和对应回调函数配对保存
    public static Dictionary<ulong, Player> playerDic;
    static bool isConnecting = false;//判断是否正在连接服务器
    static bool isClosing = false;//用于配合延迟关闭机制
    public static bool isUsePing = true;//是否启用心跳机制
    static float lastPingTime = 0;//用于记录上一次发送心跳的时间
    static float lastPongTime = 0;//用于记录上一次接收心跳的时间
    public static void Update()//供游戏逻辑类中的Update方法调用
    {
        MsgUpdate();
        PingUpdate();
        EventUpdate();
    }
    public static void MsgUpdate()//每帧处理msgList中的协议对象
    {
        if (NetManager.msgCount == 0)
            return;
        for (int i = 0; i < NetManager.maxMessageFire; i++)
        {
            MsgBase msgBase = null;
            lock (NetManager.msgList)
            {
                if (NetManager.msgList.Count > 0)
                {
                    msgBase = NetManager.msgList[0].Value;
                    NetManager.msgList.RemoveAt(0);
                    NetManager.msgCount--;
                }
            }
            if (msgBase != null)
            { FireMsg(msgBase.protoName, msgBase); }
            else
            { break; }
        }
    }
    public static void EventUpdate()//每帧处理eventList中的协议对象
    {
        if (NetManager.eventList.Count == 0)
            return;
        for (int i = 0; i < NetManager.maxEventFire; i++)
        {
            NetEvent netEvent = NetEvent.NoEvent;
            lock (NetManager.eventList)
            {
                if (NetManager.eventList.Count > 0)
                {
                    netEvent = NetManager.eventList[0].Value;
                    NetManager.eventList.RemoveAt(0);
                }
            }
            if (netEvent != NetEvent.NoEvent)
            { FireEvent(netEvent); }
            else
            { break; }
        }
    }
    private static void PingUpdate()//心跳机制
    {
        if (!isUsePing)
            return;
        if (Time.time - lastPingTime > NetManager.pingInterval)
        {
            MsgPing msgPing = new MsgPing();
            Send(msgPing);
            lastPingTime = Time.time;
        }
        if (Time.time - lastPongTime > NetManager.pingInterval * 4 && socket != null && socket.Connected)
        { FastClose(); }
    }
    public static void AddEventListener(NetEvent netEvent, EventListener listener)//为网络事件添加回调函数
    {
        if (eventListeners.ContainsKey(netEvent))
        { eventListeners[netEvent] += listener; }
        else
        { eventListeners[netEvent] = listener; }
    }
    public static void RemoveEventListener(NetEvent netEvent, EventListener listener)//移除网络事件的回调函数
    {
        if (eventListeners.ContainsKey(netEvent))
        {
            eventListeners[netEvent] -= listener;
            if (eventListeners[netEvent] == null)
            { eventListeners.Remove(netEvent); }
        }
    }
    public static void AddMsgListener(string msgName, MsgListener listener)//为消息协议添加回调函数
    {
        if (msgListeners.ContainsKey(msgName))
        { msgListeners[msgName] += listener; }
        else
        { msgListeners[msgName] = listener; }
    }
    public static void RemoveMsgListener(string msgName, MsgListener listener)//移除消息协议的回调函数
    {
        if (msgListeners.ContainsKey(msgName))
        {
            msgListeners[msgName] -= listener;
            if (msgListeners[msgName] == null)
            { msgListeners.Remove(msgName); }
        }
    }
    private static void FireEvent(NetEvent netEvent)//调用事件对应的回调函数
    {
        if (eventListeners.ContainsKey(netEvent))
        {
            eventListeners[netEvent]();
        }
    }
    private static void FireMsg(string msgName, MsgBase msgBase)//调用协议名对应的回调函数
    {
        if (msgListeners.ContainsKey(msgName))
        { msgListeners[msgName](msgBase); }
    }
    public static void Connect(string ip)//连接服务端
    {
        if (NetManager.isServer)
            return;
        if (socket != null && socket.Connected)
        {
            NetManager.AddPrint("connect fail,already connected");
            return;
        }
        if (isConnecting)
        {
            NetManager.AddPrint("connect fail,isConnecting");
            return;
        }
        InitState();
        isConnecting = true;
        socket.BeginConnect(ip, NetManager.tcpPort, ConnectCallback, socket);
    }
    private static void ConnectCallback(IAsyncResult ar)
    {
        try
        {
            Socket socket1 = (Socket)ar.AsyncState;
            socket1.EndConnect(ar);
            NetManager.AddPrint("socket connect success");
            lock (NetManager.eventList)
            {
                NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.ConnectSuccess));
            }
            isConnecting = false;
            socket1.BeginReceive(readBuff.bytes, readBuff.writeIdx, readBuff.remain, 0, ReceiveCallback, socket1);//开始接收数据
            NetManager.isClient = true;
        }
        catch (SocketException ex)
        {
            NetManager.AddPrint("socket connect fail," + ex.ToString());
            lock (NetManager.eventList)
            {
                NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.ConnectFail));
            }
            isConnecting = false;
            FastClose();
        }
    }
    public static void ReceiveCallback(IAsyncResult ar)
    {
        try
        {
            Socket socket = (Socket)ar.AsyncState;
            int count = socket.EndReceive(ar);
            if (count == 0)//如果接收到0个数据，说明服务端断开连接
            {
                FastClose();
                return;
            }
            readBuff.writeIdx += count;//更新接收缓存区的写入位置
            OnReceiveData();//处理接收到的数据
            if (readBuff.remain < 100)//如果剩余空间太小
            {
                readBuff.MoveBytes();
                readBuff.ReSize(readBuff.dataLength * 2);
            }
            socket.BeginReceive(readBuff.bytes, readBuff.writeIdx, readBuff.remain, 0, ReceiveCallback, socket);//继续循环接收
        }
        catch (SocketException ex)
        {
            NetManager.AddPrint("socket receive fail," + ex.ToString());
            lock (NetManager.eventList)
            {
                NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.ConnectClose));
            }
            FastClose();
        }
    }
    public static void OnReceiveData()
    {
        if (readBuff.dataLength <= 2)
            return;
        int readIdx = readBuff.readIdx;
        byte[] bytes = readBuff.bytes;
        Int16 bodyLength = (Int16)((bytes[readIdx + 1] << 8) | bytes[readIdx]);//手动提取包头
        if (readBuff.dataLength < bodyLength + 2)//如果数据未达到包头规定长度
            return;
        readBuff.readIdx += 2;//更新接收缓存区的读取位置
        int nameCount = 0;//协议名及对应包头所占的长度
        string protoName = MsgBase.DecodeName(readBuff.bytes, readBuff.readIdx, out nameCount);//获取协议名
        if (protoName == "")
        {
            NetManager.AddPrint("OnReceiveData MsgBase.DecodeName fail");
            return;
        }
        readBuff.readIdx += nameCount;//更新接收缓存区的读取位置
        int bodyCount = bodyLength - nameCount;//协议内容的长度
        //NetManager.AddPrint("debugBody" + bodyCount);
        MsgBase msgBase = MsgBase.Decode(protoName, readBuff.bytes, readBuff.readIdx, bodyCount);//将协议内容还原为协议对象
        readBuff.readIdx += bodyCount;//更新接收缓存区的读取位置
        readBuff.CheckAndMoveBytes();//为接收缓存区释放空间
        KeyValuePair<ClientState, MsgBase> pair = new KeyValuePair<ClientState, MsgBase>(null, msgBase);
        lock (NetManager.msgList)
        { NetManager.msgList.Add(pair); }
        NetManager.msgCount++;
        if (readBuff.dataLength > 2)//如果缓存区内还存有下一条数据
        { OnReceiveData(); }
    }
    private static void InitState()//初始化网络相关变量。连接服务端时调用
    {
        socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        readBuff = new ByteArray();
        writeQueue = new Queue<ByteArray>();
        playerDic = new Dictionary<ulong, Player>();
        NetManager.msgList = new List<KeyValuePair<ClientState, MsgBase>>();
        NetManager.msgCount = 0;
        NetManager.eventList = new List<KeyValuePair<ClientState, NetEvent>>();
        isConnecting = false;
        isClosing = false;
        lastPingTime = Time.time;
        lastPongTime = Time.time;
        if (!msgListeners.ContainsKey("MsgPong"))
        { AddMsgListener("MsgPong", OnMsgPong); }
        if (NetManager.isNoDelay)
        { socket.NoDelay = true; }
        else
        { socket.NoDelay = false; }
    }
    private static void OnMsgPong(MsgBase msgBase)//接收到心跳时的回调函数
    {
        lastPongTime = Time.time;
    }
    public static void Close()
    {
        if (isConnecting)
            return;
        if (writeQueue.Count > 0)//如果发送队列中还有数据没发完
        { isClosing = true; }//发送队列全部发完之后自动断开连接
        else//如果发送队列的数据已全部发完
        {
            FastClose();
        }
    }
    private static void FastClose()
    {
        lock (NetManager.eventList)
        {
            NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.ConnectClose));
        }
        Thread t1 = new Thread(DelaySetFalse);
        t1.Start();
        if (socket == null || !socket.Connected)
            return;
        socket.Close();
        NetManager.AddPrint("fastClo");
    }
    private static void DelaySetFalse()//延迟设为false
    {
        Thread.Sleep(1000);//留一定时间给主线程Update处理事件
        NetManager.isClient = false;
    }
    public static void Send(MsgBase msg)
    {
        if (socket == null || !socket.Connected)
            return;
        if (isConnecting)
            return;
        if (isClosing)
            return;
        byte[] nameBytes = MsgBase.EncodeName(msg);//将协议名转换为数据，并添加对应包头
        byte[] bodyBytes = MsgBase.Encode(msg);//将协议对象转换为数据
        int len = nameBytes.Length + bodyBytes.Length;//真包头
        byte[] sendBytes = new byte[2 + len];
        //以小端模式手动组装真包头
        sendBytes[0] = (byte)(len % 256);
        sendBytes[1] = (byte)(len / 256);
        Array.Copy(nameBytes, 0, sendBytes, 2, nameBytes.Length);//拼接协议名相关数据
        Array.Copy(bodyBytes, 0, sendBytes, 2 + nameBytes.Length, bodyBytes.Length);//拼接协议对象相关数据
        ByteArray ba = new ByteArray(sendBytes);
        int count = 0;//发送队列中的数据条数
        lock (writeQueue)
        {
            writeQueue.Enqueue(ba);//添加到发送列表
            count = writeQueue.Count;
        }
        if (count == 1)//count>1时，SendCallback里会自动把多出来的发完，所以这里只考虑==1的情况
        {
            try
            {
                socket.BeginSend(sendBytes, 0, sendBytes.Length, 0, SendCallback, socket);//发送数据直到队列清空为止
            }
            catch (SocketException ex)
            {
                NetManager.AddPrint("socket send fail," + ex.ToString());
                lock (NetManager.eventList)
                {
                    NetManager.eventList.Add(new KeyValuePair<ClientState, NetEvent>(null, NetEvent.ConnectClose));
                }
                FastClose();
            }
        }
    }
    public static void SendCallback(IAsyncResult ar)
    {
        Socket socket = (Socket)ar.AsyncState;
        if (socket == null || !socket.Connected)
            return;
        int count = socket.EndSend(ar);
        ByteArray ba;
        lock (writeQueue)
        { ba = writeQueue.First(); }
        ba.readIdx += count;
        if (ba.dataLength == 0)//如果队列中第一条数据已发送完毕
        {
            lock (writeQueue)
            {
                writeQueue.Dequeue();//移除发送完的数据
                ba = writeQueue.First();
            }
        }
        if (ba != null)//如果队列中还有数据
        {
            socket.BeginSend(ba.bytes, ba.readIdx, ba.dataLength, 0, SendCallback, socket);//接着发，直到队列没有数据为止
        }
        else if (isClosing)//如果队列为空，且isClosing为true
        { FastClose(); }
    }
    public static void UdpLoop()//客户端的Udp线程方法
    {
        if (NetManager.udpClient.Client == null)
        { NetManager.AddPrint("UdpClientNull"); return; }
        if (GameManager.isClientSec)
        { NetManager.AddPrint("AlreadyClient"); return; }
        while (!GameManager.isClientSec || isConnecting)
        {
            IPEndPoint remotePoint = new IPEndPoint(IPAddress.Any, 0);
            byte[] data = NetManager.udpClient.Receive(ref remotePoint);
            string mes = Encoding.UTF8.GetString(data);
            if (mes != GameManager.version.ToString())//如果这条消息不是自己刚才广播出去的那条
            {
                remotePoint.Port = int.Parse(mes);//根据发来的消息得到服务端TCP端口
                TCPPan.remPoint = remotePoint;//附线程无法调用Connect所以修改参数让主线程来Connect
                NetManager.udpClient.Close();
                break;
            }
        }
        NetManager.udpClient.Close();
    }
}
public static class P2PManager
{
    private static bool isLeaving = false;
    public static int maxMessageFire = 10;//每一次Update处理的msgList中的协议类对象的数量上限
    public static ulong oldLobID;//用于断线重连
    public static ulong curLobID;//当前所在房间的ID
    public static string lobName;//当前所在的房间名
    public static int maxMember = 10;//房间玩家上限
    private static object sendLock = new object();
    public delegate void MsgListener(MsgBase msgBase);//用于传递消息协议对应的回调函数
    private static Dictionary<string, MsgListener> msgListeners = new Dictionary<string, MsgListener>();//将具体协议名和对应回调函数配对保存
    public static Dictionary<ulong, Player> playerDic;
    private static float retryTime;

    public static void Init()
    {
        curLobID = 0;
        lobName = "";
        isLeaving = false;
        playerDic = new Dictionary<ulong, Player>();
        retryTime = Time.time;
    }
    public static void MsgUpdate()
    {
        for (int i = 0; i < NetManager.maxMessageFire; i++)
        {
            if (My.oppID > 0 && DuelManager.recMsgDic != null)//防丢失决斗msg系统
            {
                if (DuelManager.recMsgDic.ContainsKey(DuelManager.recMsgInd))
                {
                    FireMsg(DuelManager.recMsgDic[DuelManager.recMsgInd].protoName, DuelManager.recMsgDic[DuelManager.recMsgInd]);
                    DuelManager.recMsgInd++;
                }
                else if (DuelManager.recMsgDic.Keys.Any(k => k > DuelManager.recMsgInd) && Time.time - retryTime > 5)//中间漏了recMsgInd的msg
                {
                    MsgRetry retry = new MsgRetry();
                    SafeSend(retry, My.oppID);
                    retryTime = Time.time;
                    NetManager.AddPrint("RetryA:" + retry.ind);
                }
                else if (Time.time - retryTime > 12 && !DuelManager.MyTurn)//虽然中间没漏msg但在对方回合长时间收不到msg
                {
                    MsgRetry retry = new MsgRetry();
                    SafeSend(retry, My.oppID);
                    retryTime = Time.time;
                }
            }
            if (!SteamNetworking.IsP2PPacketAvailable(out uint packetSize))
                return;
            ByteArray readBuff = new ByteArray((int)packetSize);
            readBuff.writeIdx = (int)packetSize;
            if (SteamNetworking.ReadP2PPacket(readBuff.bytes, packetSize, out uint bytesRead, out CSteamID sourceID))
            {
                MsgBase msgBase = Decode(readBuff);
                if (msgBase.type == MsgType.Duel && msgBase.id == My.oppID && !DuelManager.recMsgDic.ContainsKey(msgBase.order))//若为对手发来的新的决斗Msg
                {
                    DuelManager.recMsgDic[msgBase.order] = msgBase;
                    if(DuelManager.recMsgInd<0)//若recMsgInd还未真正的初始化
                    {
                        if(msgBase.order < 0)
                        { NetManager.AddPrint("P2pUp error1"); }
                        if(msgBase.order<=10000)//若对手使用的是第一区间
                        { DuelManager.recMsgInd = 1; }
                        else if(msgBase.order <= 20000)//第二区间
                        { DuelManager.recMsgInd = 10001; }
                        else//第三区间
                        { DuelManager.recMsgInd = 20001; }
                    }
                }
                else if (msgBase != null && msgBase.type != MsgType.Duel)//若不为决斗msg
                { FireMsg(msgBase.protoName, msgBase); }
                else if (msgBase != null && !DuelManager.recMsgDic.ContainsKey(msgBase.order))//当前处于旁观状态,收到的是被旁观者发来的消息
                { FireMsg(msgBase.protoName, msgBase); }
                else
                { continue; }
            }
        }
    }
    public static byte[] Encode(MsgBase msg)//从TCP照搬的方法
    {
        byte[] nameBytes = MsgBase.EncodeName(msg);//将协议名转换为数据，并添加对应包头
        byte[] bodyBytes = MsgBase.Encode(msg);//将协议对象转换为数据
        int len = nameBytes.Length + bodyBytes.Length;//真包头
        byte[] sendBytes = new byte[2 + len];
        //以小端模式手动组装真包头
        sendBytes[0] = (byte)(len % 256);
        sendBytes[1] = (byte)(len / 256);
        Array.Copy(nameBytes, 0, sendBytes, 2, nameBytes.Length);//拼接协议名相关数据
        Array.Copy(bodyBytes, 0, sendBytes, 2 + nameBytes.Length, bodyBytes.Length);//拼接协议对象相关数据
        return sendBytes;
    }
    public static MsgBase Decode(ByteArray readBuff)//从TCP照搬的方法
    {
        MsgBase msgBase = null;
        if (readBuff.dataLength <= 2)
        { NetManager.AddPrint("P2P Decode fail1"); return msgBase; }
        int readIdx = readBuff.readIdx;
        byte[] bytes = readBuff.bytes;
        Int16 bodyLength = (Int16)((bytes[readIdx + 1] << 8) | bytes[readIdx]);//手动提取包头
        if (readBuff.dataLength < bodyLength + 2)//如果数据未达到包头规定长度
        { NetManager.AddPrint("P2P Decode fail2"); return msgBase; }
        readBuff.readIdx += 2;//更新接收缓存区的读取位置
        int nameCount = 0;//协议名及对应包头所占的长度
        string protoName = MsgBase.DecodeName(readBuff.bytes, readBuff.readIdx, out nameCount);//获取协议名
        if (protoName == "")
        {
            NetManager.AddPrint("P2P MsgBase.DecodeName fail");
            return msgBase;
        }
        readBuff.readIdx += nameCount;//更新接收缓存区的读取位置
        int bodyCount = bodyLength - nameCount;//协议内容的长度
        msgBase = MsgBase.Decode(protoName, readBuff.bytes, readBuff.readIdx, bodyCount);//将协议内容还原为协议对象
        readBuff.readIdx += bodyCount;//更新接收缓存区的读取位置
        return msgBase;
    }
    public static void AddMsgListener(string msgName, MsgListener listener)//为消息协议添加回调函数
    {
        if (msgListeners.ContainsKey(msgName))
        { msgListeners[msgName] += listener; }
        else
        { msgListeners[msgName] = listener; }
    }
    public static void RemoveMsgListener(string msgName, MsgListener listener)//移除消息协议的回调函数
    {
        if (msgListeners.ContainsKey(msgName))
        {
            msgListeners[msgName] -= listener;
            if (msgListeners[msgName] == null)
            { msgListeners.Remove(msgName); }
        }
    }
    public static void AddPlayer(Player p)//增加或更新
    {
        playerDic[p.id] = p;
    }
    private static void FireMsg(string msgName, MsgBase msgBase)//调用协议名对应的回调函数
    {
        if (msgListeners.ContainsKey(msgName))
        { msgListeners[msgName](msgBase); }
    }
    public static bool SafeSend(MsgBase msg,ulong targetID)//给指定对象发送
    {
        byte[] sendBytes = Encode(msg);
        lock (sendLock)
        {
            if (isLeaving)//如果已经离开大厅，则取消发送
            { return false; }
            CSteamID csID = (CSteamID)targetID;
            if (csID.IsValid())
            {
                bool success= SteamNetworking.SendP2PPacket(csID, sendBytes, (uint)sendBytes.Length, EP2PSend.k_EP2PSendReliable);
                if(!success)
                { NetManager.AddPrint("P2P Send fail"); }
                return success;
            }
            else
            {
                if (playerDic.ContainsKey(targetID))
                { playerDic.Remove(targetID); }
                return false;
            }
        }
    }
    public static void SafeSend(MsgBase msg)//给房间里每个其他玩家发送
    {
        byte[] sendBytes = Encode(msg);
        lock (sendLock)
        {
            if (isLeaving)//如果已经离开大厅，则取消发送
            { return; }
            List<ulong> ids = new List<ulong>(playerDic.Keys);//使用List防止操作过程中Dic出现变化
            for (int i = ids.Count-1; i >= 0; i--)
            {
                CSteamID id = (CSteamID)ids[i];
                if (id.IsValid())
                {
                    bool success = SteamNetworking.SendP2PPacket(id, sendBytes, (uint)sendBytes.Length, EP2PSend.k_EP2PSendReliable);
                    if (!success)
                    { NetManager.AddPrint("P2P Send fail"); }
                }
                else
                { playerDic.Remove(ids[i]); }
            }
        }
    }
    public static void SafeLeave()//安全离开当前Lobby
    {
        lock (sendLock)
        {
            isLeaving = true;
            SteamMatchmaking.LeaveLobby((CSteamID)curLobID);
        }
        foreach (var id in playerDic.Keys)//断开P2P连接
        {
            SteamNetworking.CloseP2PSessionWithUser((CSteamID)id);
        }
        while (SteamNetworking.IsP2PPacketAvailable(out uint size))//清空缓存区
        {
            byte[] data = new byte[size];
            SteamNetworking.ReadP2PPacket(data, size, out uint bytesRead, out CSteamID sourceID);
        }
    }
    public static void SafeLeave(ulong lobID)//安全离开指定Lobby
    {
        lock (sendLock)
        {
            isLeaving = true;
            SteamMatchmaking.LeaveLobby((CSteamID)lobID);
        }
        foreach (var id in playerDic.Keys)//断开P2P连接
        {
            SteamNetworking.CloseP2PSessionWithUser((CSteamID)id);
        }
        while (SteamNetworking.IsP2PPacketAvailable(out uint size))//清空缓存区
        {
            byte[] data = new byte[size];
            SteamNetworking.ReadP2PPacket(data, size, out uint bytesRead, out CSteamID sourceID);
        }
    }
    public static bool IsHost()//判断自己是否是房主
    {
        if (curLobID == 0)
            return false;
        CSteamID ownerID = SteamMatchmaking.GetLobbyOwner((CSteamID)curLobID);
        return My.id == ownerID.m_SteamID;
    }
}
