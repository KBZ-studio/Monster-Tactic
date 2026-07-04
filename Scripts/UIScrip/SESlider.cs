using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SESlider : MonoBehaviour
{
    private Slider slider;
    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(SliderValueChanged);
        slider.value = PlayerPrefs.GetFloat("seValue", 1);
        SoundManager.audioSE.volume = slider.value;
        SoundManager.audioSE1.volume = slider.value;
        SoundManager.audioSE2.volume = slider.value;
    }
    void SliderValueChanged(float value)//当Slider滑动时调用
    {
        SoundManager.audioSE.volume = value;
        SoundManager.audioSE1.volume = value;
        SoundManager.audioSE2.volume = value;
        PlayerPrefs.SetFloat("seValue", value);
    }
}
