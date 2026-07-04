using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ShopPan : MonoBehaviour
{
    public static ShopPan instance;
    public static List<Seller> sellers;
    public static Button refBtn;
    public static Button exitBtn;

    private void Awake()
    {
        //获取引用
        instance = this;
        sellers = new List<Seller>();
        transform.GetComponentsInChildren<Seller>(sellers);
        refBtn = transform.Find("RefBtn").GetComponent<Button>();
        exitBtn= transform.Find("ExitBtn").GetComponent<Button>();
        //绑定按钮方法
        refBtn.onClick.AddListener(OnRefClick);
        exitBtn.onClick.AddListener(OnExitClick);
    }
    private void OnEnable()
    {
        SetSellers();
    }
    public static void SetSellers()
    {
        foreach (var seller in sellers)
        {
            seller.Item = Item.Null;
        }
        for (int i = 0; i < DuelManager.MyShopItems.Count; i++)
        {
            sellers[i].Item = DuelManager.MyShopItems[i];
        }
    }
    private void OnRefClick()//刷新
    {
        //判断刷新次数限制、market里是否有剩余物品
        if (DuelManager.refreshCount < 1)
        {
            DuelManager.Display1("本回合不能再刷新了".Trans(), Color.black, Vector2.zero);
            return;
        }
        if (DuelManager.marketQue.Count < 1)
        {
            DuelManager.Display1("没有新的商品".Trans(), Color.black, Vector2.zero);
            return;
        }
        if (DuelManager.MyCash < 1)
        {
            DuelManager.Display1("金币不足".Trans(), Color.black, Vector2.zero);
            return;
        }
        if(My.ident==Identity.Duelist)
        {
            //发送Msg
            MsgItRef msgItRef = new MsgItRef();
            GameManager.SendMsg(msgItRef);
        }
        DuelManager.refreshCount--;
        DuelBehav db = new DuelBehav { behType = BehType.Refresh, pos = DuelManager.turnOwnerPos };
        DuelManager.tape.dbTape.Add(db);
    }
    private void OnExitClick()
    {
        gameObject.SetActive(false);
    }
    public static void RefAnim()//刷新时的动画
    {
        if (!instance.gameObject.activeInHierarchy)
            return;
        float animTime = 0.7f;
        foreach (var seller in sellers)
        {
            seller.animIma.sprite = seller.image.sprite;
            seller.animIma.color = new Color(1, 1, 1, 0.7f);
            seller.animIma.transform.localScale = new Vector3(1, 1, 1);
            seller.animIma.transform.DOBlendableScaleBy(new Vector2(2, 2), animTime);
            seller.animIma.DOBlendableColor(new Color(1, 1, 1, 0), animTime);
        }
    }
}
