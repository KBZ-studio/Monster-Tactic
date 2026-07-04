using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class TCPPan : MonoBehaviour
{
    public static InputField myName;//本端口的游戏名
    public static InputField roomName;//房间名
    public static InputField serverIP;
    public static InputField serverPort;
    public static Button eServerBtn;//快速建立主机
    public static Button eClientBtn;//快速连接主机
    public static Button toServerBtn;//使用本端作为服务端
    public static Button toClientBtn;//连接已有的服务端
    public static Button pan2Btn;//开关传统联机pan
    private Slider peoSli;//大厅玩家上限
    private GameObject pan2;//传统联机pan
    public static IPEndPoint remPoint;

    private void Awake()
    {
        myName = transform.Find("Name").GetComponent<InputField>();
        roomName = transform.Find("RoomName").GetComponent<InputField>();
        serverIP = transform.Find("OldTcp/IP").GetComponent<InputField>();
        serverPort = transform.Find("OldTcp/Port").GetComponent<InputField>();
        eServerBtn = transform.Find("ToServerE").GetComponent<Button>();
        eClientBtn = transform.Find("ToClientE").GetComponent<Button>();
        toServerBtn = transform.Find("OldTcp/ToServer").GetComponent<Button>();
        toClientBtn = transform.Find("OldTcp/ToClient").GetComponent<Button>();
        pan2Btn = transform.Find("OpenPan2").GetComponent<Button>();
        peoSli = transform.Find("People").GetComponentInChildren<Slider>();
        pan2 = GameObject.Find("OldTcp");
        eServerBtn.onClick.AddListener(OnEasyServer);
        eClientBtn.onClick.AddListener(OnEasyConnect);
        toServerBtn.onClick.AddListener(OnServerClick);
        toClientBtn.onClick.AddListener(OnConnectClick);
        pan2Btn.onClick.AddListener(SwitchPan2);
        serverIP.text = "0.0.0.0";
        serverPort.text = "9995";
        remPoint = null;
        pan2.SetActive(false);
    }
    private void Update()
    {
        if (remPoint != null)
        {
            NetManager.tcpPort = remPoint.Port;
            string ipStr = remPoint.Address.ToString();
            ClientManager.Connect(ipStr);
            remPoint = null;
        }
    }
    public void OnServerClick()//创建服务端
    {
        if (myName.text != "" && myName.text != null)
        { My.name = myName.text; }
        else
        { My.name = RandomName(); }
        if (roomName.text != "" && roomName.text != null)
        { My.roomName = roomName.text; }
        ServerManager.maxClient = (int)peoSli.value-1;
        if (!NetManager.CheckName(My.name))
        {
            GameManager.expPanel1.Warn("名字太长".Trans());
            return;
        }
        if (!NetManager.CheckLength(My.roomName, 10))
        {
            GameManager.expPanel1.Warn("房间名太长".Trans());
            return;
        }
        if (NetManager.isServer || NetManager.isClient)
            return;
        if (serverPort != null && serverPort.text != "")
        { NetManager.tcpPort = int.Parse(serverPort.text); }
        else
        {
            GameManager.expPanel1.Warn("端口号不能为空".Trans());
            return;
        }
        ServerManager.StartLoop();
    }
    public void OnEasyServer()//快速创建服务端
    {
        if (myName.text != "" && myName.text != null)
        { My.name = myName.text; }
        else
        { My.name = RandomName(); }
        if (roomName.text != "" && roomName.text != null)
        { My.roomName = roomName.text; }
        ServerManager.maxClient = (int)peoSli.value-1;
        if (!NetManager.CheckName(My.name))
        {
            GameManager.expPanel1.Warn("名字太长".Trans());
            return;
        }
        if (!NetManager.CheckLength(My.roomName, 10))
        {
            GameManager.expPanel1.Warn("房间名太长".Trans());
            return;
        }
        if (NetManager.isServer || NetManager.isClient)
            return;
        ServerManager.StartLoop();
    }
    public void OnConnectClick()//连接服务端
    {
        if (myName.text != "" && myName.text != null)
        { My.name = myName.text; }
        else
        { My.name = RandomName(); }
        if (!NetManager.CheckName(My.name))
        {
            GameManager.expPanel1.Warn("名字太长".Trans());
            return;
        }
        if (serverIP == null || serverIP.text == "")
        {
            GameManager.expPanel1.Warn("ip不能为空".Trans());
            return;
        }
        if (serverPort != null && serverPort.text != "")
        { NetManager.tcpPort = int.Parse(serverPort.text); }
        else
        {
            GameManager.expPanel1.Warn("端口号不能为空".Trans());
            return;
        }
        ClientManager.Connect(serverIP.text);
    }
    public void OnEasyConnect()//快速连接服务端
    {
        if (myName.text != "" && myName.text != null)
        { My.name = myName.text; }
        else
        { My.name = RandomName(); }
        if (!NetManager.CheckName(My.name))
        {
            GameManager.expPanel1.Warn("名字太长".Trans());
            return;
        }
        if (NetManager.udpClient == null || NetManager.udpClient.Client == null)
        { NetManager.InitUdp(1032); }
        string conStr = GameManager.version.ToString();
        byte[] data = Encoding.UTF8.GetBytes(conStr);
        string myIpStr = "";//本机IP
        IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (IPAddress ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                myIpStr = ip.ToString();
                break;
            }
        }
        IPAddress broadIP = NetManager.CalBroadIP(myIpStr);//广播IP
        IPEndPoint broadPoint = new IPEndPoint(broadIP, NetManager.udpPort);
        NetManager.udpClient.Send(data, data.Length, broadPoint);
        Thread udpThread = new Thread(ClientManager.UdpLoop);
        udpThread.Start();
    }
    public void SwitchPan2()
    {
        pan2.SetActive(!pan2.activeSelf);
    }
    public static string RandomName()//随机一个名字
    {
        int num= Random.Range(0, 1000);
        return num.ToString();
    }
}
