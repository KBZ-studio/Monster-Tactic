using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;

/// <summary>
/// 局域网客户端封装类
/// </summary>
public class ClientState
{
    public Socket socket;
    public ByteArray readBuff = new ByteArray();//用于接收来自该端口的数据
    public long lastPingTime = 0;//上一次收到心跳的时间
    public Player player=new Player();
    public bool isClosing = false;//用于配合延迟关闭机制
    public Queue<ByteArray> writeQueue = new Queue<ByteArray>();//用于存储即将发送到该客户端的数据
}
