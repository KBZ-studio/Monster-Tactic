using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour//挂到物体上使用
{
    public Queue<GameObject> que;//存储对象的队列
    private GameObject prefab;//对象模板
    public delegate void Handle1(GameObject obj);
    public Handle1 getHandle1;//Get的监听方法
    public Handle1 recyHandle1;//Recyc的监听方法

    private void Awake()
    {
        if (que == null)
        { que = new Queue<GameObject>(); }
    }
    public void InitPool(GameObject pref, int InitCount = 0, Handle1 getHand = null, Handle1 recycHand = null)
    {
        prefab = pref;
        if(que==null)
        { que = new Queue<GameObject>(); }
        else
        { CleanUp(); }

        for (int i = 0; i < InitCount; i++)//根据设定的初始数量来生成初始对象
        {
            GameObject obj = Instantiate(prefab);
            obj.transform.SetParent(transform);
            obj.SetActive(false);
            que.Enqueue(obj);
        }
        getHandle1 = getHand;
        recyHandle1 = recycHand;
    }
    public GameObject Get()//获取对象
    {
        GameObject obj;
        if (que.Count > 0)//从池里取出
        {
            obj = que.Dequeue();
            obj.SetActive(true);
        }
        else//生成新的对象
        {
            obj = Instantiate(prefab);
            obj.transform.SetParent(transform);
        }
        getHandle1?.Invoke(obj);//如果不为空则调用监听委托
        return obj;
    }
    public GameObject Get(Vector3 position)
    {
        GameObject obj;
        if (que.Count > 0)//如果池里还有可用的对象
        {
            obj = que.Dequeue();
            obj.SetActive(true);
        }
        else
        {
            obj = Instantiate(prefab);
            obj.transform.SetParent(transform);
        }
        obj.transform.position = position;
        getHandle1?.Invoke(obj);//如果不为空则调用监听委托
        return obj;
    }
    public void Recyc(GameObject obj)//回收对象
    {
        obj.SetActive(false);
        obj.transform.SetParent(transform);
        que.Enqueue(obj);
        recyHandle1?.Invoke(obj);//如果不为空则调用监听委托
    }
    public void Recyc(GameObject obj, float time)//一定时间后回收
    {
        StartCoroutine(RecycTimer(obj, time));
    }
    private IEnumerator RecycTimer(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);
        obj.SetActive(false);
        obj.transform.SetParent(transform);
        que.Enqueue(obj);
        recyHandle1?.Invoke(obj);
    }
    public void CleanUp()//清空池里所有对象
    {
        int count = que.Count;
        for (int i = 0; i < count; i++)
        {
            GameObject obj = que.Dequeue();
            Destroy(obj);
        }
    }
}
