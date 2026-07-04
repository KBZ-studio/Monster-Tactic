using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;

/// <summary>
/// 协议基础类：与原版相同
/// </summary>
public class MsgBase
{
    public string protoName = "";//具体协议类的类名
    public int order = -1;//顺序号，用于保证steam模式下duel的准确性
    public ulong id = My.id;
    public MsgType type;
    public static byte[] Encode(MsgBase msgBase)//将具体协议类的对象转换成数据
    {
        string s = JsonUtility.ToJson(msgBase);//转换成string格式的json文本
        return Encoding.UTF8.GetBytes(s);//由string格式转换成数据
    }
    public static MsgBase Decode(string protoName, byte[] bytes, int offset, int count)//从数据中取出具体协议类的对象
    {
        string s = Encoding.UTF8.GetString(bytes, offset, count);//从数据还原为string格式的json文本
        MsgBase msgBase = (MsgBase)JsonUtility.FromJson(s, Type.GetType(protoName));//从string格式还原为协议对象
        return msgBase;
    }
    public static byte[] EncodeName(MsgBase msgBase)//将具体协议类的类名转换成数据，并添加类名对应的包头
    {
        byte[] nameBytes = Encoding.UTF8.GetBytes(msgBase.protoName);
        Int16 len = (Int16)nameBytes.Length;
        byte[] bytes = new byte[2 + len];
        //以小端模式手动组装类名的包头
        bytes[0] = (byte)(len % 256);
        bytes[1] = (byte)(len / 256);
        Array.Copy(nameBytes, 0, bytes, 2, len);//将类名数据存储到类名包头的后面
        return bytes;
    }
    public static string DecodeName(byte[] bytes, int offset, out int count)//从数据中取出具体协议类的类名
    {
        count = 0;//类名及对应包头占用的数据长度。如果解码不成功，则为0
        if (offset + 2 > bytes.Length)
        { return ""; }
        Int16 len = (Int16)((bytes[offset + 1] << 8) | bytes[offset]);//以小端模式手动提取类名的包头
        if (len <= 0)
        { return ""; }
        if (offset + 2 + len > bytes.Length)
        { return ""; }
        count = 2 + len;
        string name = Encoding.UTF8.GetString(bytes, offset + 2, len);
        return name;
    }
}
public enum MsgType
{
    System,
    State,
    Oper,
    Chat,
    Duel,
}