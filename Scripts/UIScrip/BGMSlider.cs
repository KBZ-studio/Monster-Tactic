using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BGMSlider : MonoBehaviour
{
    private Slider slider;
    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(SliderValueChanged);
        slider.value = PlayerPrefs.GetFloat("bgmValue", 1);
        SoundManager.audioBGM.volume = slider.value;
    }
    void SliderValueChanged(float value)//当Slider滑动时调用
    {
        SoundManager.audioBGM.volume = value;
        PlayerPrefs.SetFloat("bgmValue", value);
    }
}
