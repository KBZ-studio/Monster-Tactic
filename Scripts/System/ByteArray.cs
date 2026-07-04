using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 数据缓存区封装类改：与之前相同
/// </summary>
public class ByteArray
{
    public byte[] bytes;//缓存区
    const int defaultSize = 4096;//缓存区默认大小,由于每次同步Situ的数据量有2000~3000,所以设置成这个数值
    int initSize;//缓存区大小初始值
    private int capacity;//缓存区实际大小
    public int readIdx = 0;//缓存区读取位置
    public int writeIdx = 0;//缓存区写入位置
    public int remain { get { return capacity - writeIdx; } }//缓存区剩余空间
    public int dataLength { get { return writeIdx - readIdx; } }//缓存区中的有效数据长度
    public ByteArray(int size = defaultSize)
    {
        bytes = new byte[size];
        capacity = size;
        initSize = size;
        readIdx = 0;
        writeIdx = 0;
    }
    public ByteArray(byte[] defaultBytes)
    {
        bytes = defaultBytes;
        capacity = defaultBytes.Length;
        initSize = defaultBytes.Length;
        readIdx = 0;
        writeIdx = defaultBytes.Length;
    }
    public void ReSize(int size)//缓存区扩容
    {
        if (size < capacity)
            return;
        capacity = size * 2;
        byte[] newBytes = new byte[capacity];
        Array.Copy(bytes, readIdx, newBytes, 0, writeIdx - readIdx);
        bytes = newBytes;
        writeIdx = dataLength;
        readIdx = 0;
    }
    public void CheckAndMoveBytes()//在不影响性能的前提下，释放空间
    {
        if (dataLength < 8)
            MoveBytes();
    }
    public void MoveBytes()//释放缓存区中的无效空间
    {
        if (dataLength > 0)
        { Array.Copy(bytes, readIdx, bytes, 0, dataLength); }
        writeIdx = dataLength;
        readIdx = 0;
    }
    public int Write(byte[] bs, int offset, int count)//往缓存区写入数据
    {
        count = Math.Min(count, bs.Length - offset);
        if (remain < count)
        { ReSize(writeIdx + count); }
        Array.Copy(bs, offset, bytes, writeIdx, count);
        writeIdx += count;
        return count;
    }
    public int Read(byte[] bs, int offset, int count)//从缓存区提取数据
    {
        count = Math.Min(count, dataLength);//count最大不能超过length
        Array.Copy(bytes, readIdx, bs, offset, count);
        readIdx += count;
        CheckAndMoveBytes();
        return count;
    }
    public Int16 ReadInt16()//提取缓存区中的包头
    {
        if (dataLength < 2)
            return 0;
        Int16 head = (Int16)((bytes[readIdx + 1] << 8) | bytes[readIdx]);
        readIdx += 2;
        CheckAndMoveBytes();
        return head;
    }
    public override string ToString()//用于调试
    {
        return BitConverter.ToString(bytes, readIdx, dataLength);
    }
    public string Debug()//用于调试
    {
        return string.Format("readIdx:{0}  writeIdx:{1}  bytes:{2}", readIdx, writeIdx, BitConverter.ToString(bytes, 0, bytes.Length));
    }
}
