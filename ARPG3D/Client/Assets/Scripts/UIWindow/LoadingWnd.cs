using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingWnd : WindowRoot
{
    public Text Text_Tips;
    public Text Text_Percent;

    public Image Img_Slider;
    public Image Img_SliderHead;
    //进度条的宽
    private float sliderWidth;
    protected override void InitWnd()
    {
        base.InitWnd();
        sliderWidth = Img_Slider.rectTransform.sizeDelta.x;
        SetText(Text_Tips, "这是一条游戏Tips");
        SetText(Text_Percent, "0%");
        Img_Slider.fillAmount = 0;
        Img_SliderHead.rectTransform.anchoredPosition = new Vector2(-sliderWidth/2, 0);
    }

    //改变进度条的值
    public void SetProgress(float value)
    {
        SetText(Text_Percent, (int)(value * 100) + "%");
        Img_Slider.fillAmount = value;
        Img_SliderHead.rectTransform.anchoredPosition = new Vector2(sliderWidth * value - sliderWidth / 2, 0);
    }
}
