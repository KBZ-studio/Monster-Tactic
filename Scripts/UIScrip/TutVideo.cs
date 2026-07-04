using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class TutVideo : MonoBehaviour
{
    public VideoPlayer vp;
    public RawImage rImg;
    private Button btn;

    private void Awake()
    {
        btn = transform.GetComponentInChildren<Button>();
        rImg= transform.GetComponent<RawImage>();
        vp = transform.GetComponent<VideoPlayer>();
        btn.onClick.AddListener(OnBtn);
        vp.loopPointReached += OnFinish;
    }
    public void SetClip(VideoClip clip)
    {
        vp.clip = clip;
        vp.Prepare();
        StartCoroutine(WaitForShowFirstFrame());
    }
    IEnumerator WaitForShowFirstFrame()
    {
        while (!vp.isPrepared)
        {
            yield return null;
        }
        vp.frame = 0;
        vp.Play();
        vp.Pause(); // 立即暂停，显示第一帧
    }
    public void Stop()
    {
        vp.Stop();
        btn.gameObject.SetActive(true);
    }
    private void OnBtn()
    {
        vp.Play();
        btn.gameObject.SetActive(false);
    }
    private void OnFinish(VideoPlayer vp)
    {
        btn.gameObject.SetActive(true);
    }
}
