using Pixeye.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public static AudioSource audioBGM;
    public static AudioSource audioSE;//效果音
    public static AudioSource audioSE1;//备用效果音
    public static AudioSource audioSE2;//效果音2号
    public static AudioSource audioSystem;//系统音

    [Foldout("BGM", true)] public AudioClip bgmDuel;//决斗时通用BGM
    public AudioClip bgmMenu;//主菜单
    public AudioClip bgmSel;//选择界面
    [Foldout("BGM", false)] public AudioClip bgmGall;//鉴赏界面
    public List<GroupBGM> groupBGMs;
    public List<BtnTypeSV> btnTypeSVs;

    [Foldout("SV", true)] public AudioClip clickSV1;
    public AudioClip clickSV2;
    public AudioClip invalidSV;//无法点击提示音
    public AudioClip dChatSV;//决斗快捷消息提示音
    [Foldout("SV", false)] public AudioClip warnSV;//公告框弹出音
    [Foldout("BaseSE", true)] public AudioClip myTurnSE;//轮到自己行动
    public AudioClip perishSE;//阵亡音
    public AudioClip perishSE2;//基地阵亡音
    public AudioClip moveSE;
    public AudioClip attackSE;
    public AudioClip skillSE;
    public AudioClip summonSE;//召唤
    public AudioClip summonSE2;//特殊召唤
    public AudioClip getSE;//得到物品
    [Foldout("BaseSE", false)] public AudioClip useSE;//使用物品
    [Foldout("SystemSE", true)] public AudioClip winSE;//胜利
    public AudioClip loseSE;//失败
    public AudioClip selSE;//开始选择
    public AudioClip newOppSE;//网络对手出现
    public AudioClip cardSE;//摆放cm
    [Foldout("SystemSE", false)] public AudioClip startSE;//开始决斗

    [Foldout("SkillSound", true)] public AudioClip hardHitSE;
    public AudioClip superHitSE;
    public AudioClip desHardHitSE;
    public AudioClip strikeWeakSE;
    public AudioClip huntGiantSE;
    public AudioClip combHitSE;
    public AudioClip demolitionSE;
    public AudioClip judgeSE;
    public AudioClip suckSE;
    public AudioClip suppressSE;
    public AudioClip killSE;
    public AudioClip transfSE;
    public AudioClip teleportSE;
    public AudioClip dashAttackSE;
    public AudioClip lineAttackSE;
    public AudioClip stabSE;
    public AudioClip auLaserSE;
    public AudioClip crossSE;
    public AudioClip circleSlashSE;
    public AudioClip explodeSE;
    public AudioClip shootSE;
    public AudioClip snipeSE;
    public AudioClip desShootSE;
    public AudioClip magicArrowSE;
    public AudioClip getArrowSE;
    public AudioClip implosionSE;
    public AudioClip ruinCitySE;
    public AudioClip cannonSE;
    public AudioClip deathInformSE;
    public AudioClip massDistortionSE;
    public AudioClip fireRainSE;
    public AudioClip armageddonSE;
    public AudioClip doomShineSE;
    public AudioClip clearSE;
    public AudioClip stateAttackSE;
    public AudioClip cureSE;
    public AudioClip regenerateSE;
    public AudioClip rebornSE;
    public AudioClip cheerSE;
    public AudioClip temptSE;
    public AudioClip attractSE;
    public AudioClip contributeSE;
    public AudioClip stealSE;
    public AudioClip absorbSE;
    public AudioClip arcaneAbsorbSE;
    public AudioClip fusionSE;
    public AudioClip evocateSE;
    [Foldout("SkillSound", false)] public AudioClip doomRitualSE;

    private void Awake()
    {
        instance = this;
        audioBGM = transform.Find("AudioBGM").GetComponent<AudioSource>();
        audioSE = transform.Find("AudioSE").GetComponent<AudioSource>();
        audioSE1 = transform.Find("AudioSE1").GetComponent<AudioSource>();
        audioSE2 = transform.Find("AudioSE2").GetComponent<AudioSource>();
        audioSystem = transform.Find("AudioSystem").GetComponent<AudioSource>();
        audioBGM.loop = true;
        DontDestroyOnLoad(gameObject);
        foreach (var grBGM in instance.groupBGMs)
        {
            GameManager.grBgmDic.Add(grBGM.group, grBGM.bgmClip);
        }
        foreach (var typeSE in instance.btnTypeSVs)
        {
            GameManager.btnSvDic.Add(typeSE.type, typeSE.clip);
        }
        audioBGM.volume = PlayerPrefs.GetFloat("bgmValue", 1);
        audioSE.volume = PlayerPrefs.GetFloat("seValue", 1);
        audioSE2.volume = PlayerPrefs.GetFloat("seValue", 1);
    }
    public static void PlayBGM(AudioClip clip)
    {
        if (clip == null)
            return;
        audioBGM.clip = clip;
        audioBGM.Play();
    }
    public static void PlaySE(AudioClip clip)
    {
        if (clip == null)
            return;
        if (audioSE.isPlaying)
        {
            PlaySE1(clip);//使用备用AC播放
            return; 
        }
        audioSE.clip = clip;
        audioSE.Play();
    }
    private static void PlaySE1(AudioClip clip)
    {
        if (clip == null)
            return;
        if (audioSE1.isPlaying)
            return;
        audioSE1.clip = clip;
        audioSE1.Play();
    }
    public static void PlaySE2(AudioClip clip)
    {
        if (clip == null)
            return;
        audioSE2.clip = clip;
        audioSE2.Play();
    }
    public static void PlaySV(AudioClip clip)
    {
        if (clip == null)
            return;
        audioSystem.clip = clip;
        audioSystem.Play();
    }
}
