using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

[Serializable]
public class TutorItem : ScriptableObject//每页里具体的每一项
{
    public Tutorial tutorial;//所属教程
    public int page;//所属页码
    public int order;//在该页里出现的顺序
    public string text;
    public Sprite sprite;
    public VideoClip video;
}

