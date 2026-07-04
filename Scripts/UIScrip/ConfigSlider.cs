using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigSlider : MonoBehaviour
{
    private Slider slider;
    private Text numText;

    private void Awake()
    {
        slider = transform.GetComponentInChildren<Slider>();
        numText = transform.Find("Count").GetComponent<Text>();
        slider.onValueChanged.AddListener(SliderValueChanged);
        numText.text=slider.value.ToString();
    }
    void SliderValueChanged(float value)//当Slider滑动时调用
    {
        numText.text = value.ToString();
    }
}
