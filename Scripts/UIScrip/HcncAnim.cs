using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;

/// <summary>
/// Here Comes a new challenger特效
/// </summary>
public class HcncAnim : MonoBehaviour
{
    public static HcncAnim instance;
    public static Transform group;//阵营图片的父级
    public static Transform prompt;//提示图
    public static Transform info;//对手信息的父级
    public static Image groupIm;
    public static Image rankIm;//对手段位图
    public static Text nameTxt;//对手名字
    public static TransformSaver tfsGroup;
    public static TransformSaver tfsProm;
    public static Vector3 origPos;

    private void Awake()
    {
        instance = this;
        //获取各部件引用
        group = transform.Find("Group");
        prompt = transform.Find("Prompt");
        info = transform.Find("Info");
        groupIm = group.transform.Find("GroupIm").GetComponent<Image>();
        rankIm= info.transform.Find("RankIm").GetComponent<Image>();
        nameTxt= info.GetComponentInChildren<Text>();
        //记录各部件的原始位置
        tfsGroup = new TransformSaver(group);
        tfsGroup.SetPos(new Vector2(626, 450));//设置一个合适的起始位置
        tfsProm = new TransformSaver(prompt);
        origPos = instance.gameObject.transform.position;
        gameObject.SetActive(false);
    }
    public static void Anim()
    {
        Reset();
        nameTxt.text = My.OppName.FiltName(GameConfig.bloOthNa);
        groupIm.sprite = GameManager.groupDic[My.OppGroup].sprite;//设置对手阵营图片
        if (true)//后期改成判断是否排位模式
        {
            rankIm.gameObject.SetActive(false);
        }
        else
        {
            //设置对手段位图片
        }
        Vector2 target = new Vector2(1220f,450f);
        Sequence seq = DOTween.Sequence();
        seq.Join(group.DOScale(new Vector2(2, 2), 0.3f));
        seq.Join(prompt.DOMove(target, 0.3f));
        seq.AppendInterval(1f);
        seq.AppendCallback(() => SceneManager.LoadScene("duel"));//回调函数
        seq.AppendCallback(() => instance.gameObject.SetActive(false));
        SoundManager.PlaySE(SoundManager.instance.newOppSE);
    }
    public static void Reset()
    {
        instance.gameObject.SetActive(true);
        tfsGroup.Restore(group);
        tfsProm.Restore(prompt);
        instance.gameObject.transform.position = origPos;
        rankIm.gameObject.SetActive(true);
    }
}
public class TransformSaver//用于保存/还原之前的tf参数
{
    private Vector3 savedPosition;
    private Quaternion savedRotation;
    private Vector3 savedScale;

    public TransformSaver(Transform tf)
    {
        savedPosition = tf.position;
        savedRotation = tf.rotation;
        savedScale = tf.localScale;
    }
    public void Restore(Transform tf)
    {
        tf.position = savedPosition;
        tf.rotation = savedRotation;
        tf.localScale = savedScale;
    }
    public void SetPos(Vector3 pos)
    {
        savedPosition = pos;
    }
}
