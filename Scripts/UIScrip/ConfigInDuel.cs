using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigInDuel : MonoBehaviour
{
    public Slider bgmSlider;
    public Slider seSlider;
    public Dropdown resDropdown;
    public Button closeBtn;

    private void Awake()
    {
        bgmSlider=transform.Find("BGMSlider").GetComponent<Slider>();
        seSlider = transform.Find("SESlider").GetComponent<Slider>();
        resDropdown = transform.Find("ResDropDown").GetComponent<Dropdown>();
        closeBtn= transform.Find("Close").GetComponent<Button>();

        bgmSlider.onValueChanged.AddListener(BGMsliderValueChanged);
        bgmSlider.value = PlayerPrefs.GetFloat("bgmValue", 1);
        SoundManager.audioBGM.volume = bgmSlider.value;

        seSlider.onValueChanged.AddListener(SEsliderValueChanged);
        seSlider.value = PlayerPrefs.GetFloat("seValue", 1);
        SoundManager.audioSE.volume = seSlider.value;
        SoundManager.audioSE1.volume = seSlider.value;
        SoundManager.audioSE2.volume = seSlider.value;

        resDropdown.onValueChanged.AddListener(ResDropValueChanged);
        resDropdown.value = PlayerPrefs.GetInt("resolValue", 0);
        for (int i = 0; i < resDropdown.options.Count; i++)
        {
            resDropdown.options[i].text = resDropdown.options[i].text.Trans();
        }
        switch (resDropdown.value)
        {
            case 0: Screen.SetResolution(1600, 900, false); break;
            case 1: Screen.SetResolution(1600, 900, true); break;
            default: Screen.SetResolution(1600, 900, false); break;
        }
        closeBtn.onClick.AddListener(OnClose);
    }
    void BGMsliderValueChanged(float value)
    {
        SoundManager.audioBGM.volume = value;
        PlayerPrefs.SetFloat("bgmValue", value);
    }
    void SEsliderValueChanged(float value)//当Slider滑动时调用
    {
        SoundManager.audioSE.volume = value;
        SoundManager.audioSE1.volume = value;
        SoundManager.audioSE2.volume = value;
        PlayerPrefs.SetFloat("seValue", value);
    }
    void ResDropValueChanged(int value)
    {
        switch (value)
        {
            case 0: Screen.SetResolution(1600, 900, false); break;
            case 1: Screen.SetResolution(1600, 900, true); break;
            default: Screen.SetResolution(1600, 900, false); break;
        }
        PlayerPrefs.SetInt("resolValue", value);
    }
    void OnClose()
    {
        gameObject.SetActive(false);
    }
}
