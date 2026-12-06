using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemEntityHP : MonoBehaviour
{
    public Text Text_Critical;
    public Animation Anim_Critical;

    public Text Text_Dodge;
    public Animation Anim_Dodge;

    public Text Text_Hp;
    public Animation Anim_Hp;

    public Image Img_GrayHpPrg;
    public Image Img_RedHpPrg;

    private int maxHp;
    private float curHpValue;
    private float targetHpValue;

    private Transform Trans_HpRoot;
    private RectTransform Rect_hp;

    private float scaleRate = 1.0F * Constants.ScreenStandardHeight / Screen.height;

    public void InitItemInfo(Transform trans, int hp)
    {
        Trans_HpRoot = trans;
        Rect_hp = transform.GetComponent<RectTransform>();
        maxHp = hp;
        Img_GrayHpPrg.fillAmount = 1;
        Img_RedHpPrg.fillAmount = 1;
    }

    private void Update()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(Trans_HpRoot.position);
        Rect_hp.anchoredPosition = screenPos * scaleRate;

        UpdateHpPrg();
        Img_GrayHpPrg.fillAmount = curHpValue;
    }
    private void UpdateHpPrg()
    {
        if(Mathf.Abs(curHpValue - targetHpValue) < Constants.AccelerHPSpeed * Time.deltaTime)
        {
            curHpValue = targetHpValue;
        }
        else if (curHpValue > targetHpValue)
        {
            curHpValue -= Constants.AccelerHPSpeed * Time.deltaTime;
        }
        else
        {
            curHpValue += Constants.AccelerHPSpeed * Time.deltaTime;
        }
    }

    public void SetCritical(int critical)
    {
        Anim_Critical.Stop();
        Text_Critical.text = "暴击 " + critical;
        Anim_Critical.Play();
    }

    public void SetDodge()
    {
        Anim_Dodge.Stop();
        Text_Dodge.text = "闪避";
        Anim_Dodge.Play();
    }

    public void SetHurt(int hurt)
    {
        Anim_Hp.Stop();
        Text_Hp.text = "-" + hurt;
        Anim_Hp.Play();
    }

    public void SetHpPrg(int oldValue, int newValue)
    {
        curHpValue = 1.0f * oldValue / maxHp;
        targetHpValue = 1.0f * newValue / maxHp;
        Img_RedHpPrg.fillAmount = targetHpValue;

    }
}
