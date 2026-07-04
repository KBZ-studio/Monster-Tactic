using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class TutorBook : MonoBehaviour
{
    public static TutorBook instance;
    public static int poIndex;
    public static List<PageOrder> pageOrders;
    public static Dictionary<int, TutorItem[]> contentDic;
    public static Transform titlePan;
    public static Text titleTxt;
    public static Button closeBtn;
    public static Button lastBtn;
    public static Button nextBtn;
    public static Transform txtPan;
    public static Text txt;
    public static RectTransform rtfCur;
    public static Transform parent;
    public static Transform recyParent;
    public static Queue<Image> imgQue;//存放使用中的对象
    public static Queue<TutVideo> tvpQue;
    public static float spacing = 50f;
    public static float durat = 0.3f;
    public GameObject igPref;
    public GameObject vpPref;
    public GameObject txtPref;
    private Vector2 lastMousePosition;
    private bool isUIVisible = true;
    private static Coroutine imcCorout;

    private void Awake()
    {
        instance = this;
        parent = transform.Find("Parent");
        recyParent = transform.Find("RecyPool");
        titlePan = transform.Find("Title");
        titleTxt = transform.Find("Title/Text").GetComponent<Text>();
        closeBtn= transform.Find("Close").GetComponent<Button>();
        lastBtn = transform.Find("Last").GetComponent<Button>();
        nextBtn = transform.Find("Next").GetComponent<Button>();
        txtPan = transform.Find("TextPan");
        txt = transform.Find("TextPan/Text").GetComponent<Text>();
        closeBtn.onClick.AddListener(OnClose);
        lastBtn.onClick.AddListener(OnLast);
        nextBtn.onClick.AddListener(OnNext);
        imgQue = new Queue<Image>();
        tvpQue = new Queue<TutVideo>();
    }
    private void Update()
    {
    }
    private void OnEnable()
    {
        lastMousePosition = Input.mousePosition;
        poIndex = 0;
        lastBtn.interactable = false;
        string titleKey= $"教学名&{TutorLabel.selectLabel.tutorial}";
        titleTxt.text = titleKey.Trans();
        contentDic = GameManager.tutorDic[TutorLabel.selectLabel.tutorial];
        pageOrders = new List<PageOrder>();
        int p = 1;
        int o = 0;
        while(true)
        {
            pageOrders.Add(new PageOrder(p, o));
            if (o + 1 < contentDic[p].Length && contentDic[p][o + 1] != null)
            { o++; }
            else if (p < contentDic.Count)
            {
                p++;
                o = 0;
            }
            else
            {
                break;
            }
        }
        if (poIndex >= pageOrders.Count - 1)//只有一个item
        { nextBtn.interactable = false; }
        else
        { nextBtn.interactable = true; }
        if(rtfCur!=null)
        {
            rtfCur.anchoredPosition = new Vector2(-rtfCur.sizeDelta.x - spacing, 0);//把以前残留的先移走
            rtfCur = null;
        }
        SetPageContent();
        imcCorout = StartCoroutine(IdleMouseCheck());
    }
    private IEnumerator IdleMouseCheck()//光标闲置则隐藏UI
    {
        float idleTime = 2f;//光标停止多少秒才会隐藏UI
        float checkInterval = 1f; // 检查间隔（秒）
        float idleTimer = 0f;//计时器
        float moveThreshold = 10f;//移动多远才算移动
        float edgeThreshold = 100f;//距边缘多远才算远离画面边缘
        while (true)
        {
            bool inEdge = false;//是否靠近画面边缘
            Vector2 curMousePos = Input.mousePosition;
            float distance = Vector2.Distance(curMousePos, lastMousePosition);

            if (curMousePos.x <= edgeThreshold ||
                curMousePos.x >= Screen.width - edgeThreshold
                )
            {
                inEdge = true;
            }
            if (distance > moveThreshold || inEdge)// 光标移动
            {
                idleTimer = 0f;
                if (!isUIVisible)
                {
                    titlePan.gameObject.SetActive(true);
                    closeBtn.gameObject.SetActive(true);
                    lastBtn.gameObject.SetActive(true);
                    nextBtn.gameObject.SetActive(true);
                    isUIVisible = true;
                }
            }
            else// 光标静止
            {
                idleTimer += checkInterval;

                if (idleTimer >= idleTime && isUIVisible)
                {
                    titlePan.gameObject.SetActive(false);
                    closeBtn.gameObject.SetActive(false);
                    lastBtn.gameObject.SetActive(false);
                    nextBtn.gameObject.SetActive(false);
                    isUIVisible = false;
                }
            }
            lastMousePosition = curMousePos;
            yield return new WaitForSeconds(checkInterval);
        }
    }
    private static void OnLast()
    {
        poIndex--;
        nextBtn.interactable = true;
        SetPageContent(false);
        if (poIndex==0)
        { lastBtn.interactable = false; }
    }
    private static void OnNext()
    {
        poIndex++;
        lastBtn.interactable = true;
        SetPageContent();
        if (poIndex >= pageOrders.Count - 1)
        { nextBtn.interactable = false; }
    }
    private void OnClose()
    {
        StopCoroutine(imcCorout);
        gameObject.SetActive(false);
        TutorPan.instance.gameObject.SetActive(true);
    }
    private static void SetPageContent(bool doAnim=true)
    {
        foreach (var tvp in tvpQue)
        {
            tvp.Stop();
        }
        PageOrder po = pageOrders[poIndex];
        TutorItem item = contentDic[po.page][po.order];
        if (!string.IsNullOrEmpty(item.text))
        {
            txtPan.gameObject.SetActive(true);
            txt.text = string.Format("教学*{0}*", item.text).Trans();
        }
        else if (item.video != null)
        {
            txtPan.gameObject.SetActive(false);
            TutVideo tvp = GetTvp();
            tvp.SetClip(item.video);
            RectTransform rtfVp = tvp.GetComponent<RectTransform>();
            if (rtfCur != null && doAnim)
            {
                RectTransform rtfOld = rtfCur;
                float oldWidth = rtfOld.sizeDelta.x;
                rtfVp.anchoredPosition = new Vector2(oldWidth + spacing, 0);
                //让新的把旧的挤过去的动画
                Sequence seq = DOTween.Sequence();
                seq.Append(rtfVp.DOAnchorPosX(0, durat));
                seq.Append(rtfOld.DOAnchorPosX(-oldWidth - spacing, durat));
            }
            else if (rtfCur != null && !doAnim)
            {
                RectTransform rtfOld = rtfCur;
                float oldWidth = rtfOld.sizeDelta.x;
                rtfVp.anchoredPosition = new Vector2(0, 0);
                rtfOld.anchoredPosition = new Vector2(-oldWidth - spacing, 0);
            }
            else
            {
                rtfVp.anchoredPosition = new Vector2(0, 0);
                tvp.rImg.color = new Color(1, 1, 1, 0);
                Sequence seq = DOTween.Sequence();
                seq.Append(tvp.rImg.DOColor(Color.white, 1));
            }
            rtfCur = rtfVp;//把rtfCur设置成新的
        }
        else if (item.sprite != null)
        {
            txtPan.gameObject.SetActive(false);
            Image img = GetImg();
            img.sprite = item.sprite;
            RectTransform rtfImg = img.GetComponent<RectTransform>();
            if (rtfCur != null && doAnim)
            {
                RectTransform rtfOld = rtfCur;
                float oldWidth = rtfOld.sizeDelta.x;
                rtfImg.anchoredPosition = new Vector2(oldWidth + spacing, 0);
                //让新的把旧的挤过去
                Sequence seq = DOTween.Sequence();
                seq.Append(rtfImg.DOAnchorPosX(0, durat));
                seq.Append(rtfOld.DOAnchorPosX(-oldWidth - spacing, durat));
            }
            else if (rtfCur != null && !doAnim)
            {
                RectTransform rtfOld = rtfCur;
                float oldWidth = rtfOld.sizeDelta.x;
                rtfImg.anchoredPosition = new Vector2(0, 0);
                rtfOld.anchoredPosition = new Vector2(-oldWidth - spacing, 0);
            }
            else
            {
                rtfImg.anchoredPosition = new Vector2(0, 0);
                img.color = new Color(1, 1, 1, 0);
                Sequence seq = DOTween.Sequence();
                seq.Append(img.DOColor(Color.white, 1));
            }
            rtfCur = rtfImg;//把rtfCur设置成新的
        }
    }
    private static TutVideo GetTvp()
    {
        TutVideo tvp;
        if (tvpQue.Count > 1)
        {
            tvp = tvpQue.Dequeue();
        }
        else
        {
            tvp = Instantiate(instance.vpPref,parent).GetComponent<TutVideo>();
        }
        tvpQue.Enqueue(tvp);
        return tvp;
    }
    private static Image GetImg()
    {
        Image img;
        if (imgQue.Count > 1)
        {
            img = imgQue.Dequeue();
        }
        else
        {
            img = Instantiate(instance.igPref,parent).GetComponent<Image>();
        }
        imgQue.Enqueue(img);
        return img;
    }
}
public struct PageOrder
{
    public int page;
    public int order;
    public PageOrder(int p,int o)
    {
        page = p;
        order = o;
    }
}
