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
    private CanvasGroup hpCanvasGroup;

    private float scaleRate = 1.0F * Constants.ScreenStandardHeight / Screen.height;

    public void InitItemInfo(Transform trans, int hp)
    {
        Trans_HpRoot = trans;
        Rect_hp = transform.GetComponent<RectTransform>();
        hpCanvasGroup = GetComponent<CanvasGroup>();
        if (hpCanvasGroup == null)
        {
            hpCanvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        hpCanvasGroup.alpha = 0;
        hpCanvasGroup.blocksRaycasts = false;
        hpCanvasGroup.interactable = false;
        maxHp = hp;
        Img_GrayHpPrg.fillAmount = 1;
        Img_RedHpPrg.fillAmount = 1;
    }

    private void Update()
    {
        UpdateHpPrg();
        Img_GrayHpPrg.fillAmount = curHpValue;
    }

    private void OnEnable()
    {
        if (hpCanvasGroup != null) hpCanvasGroup.alpha = 0;
        Canvas.willRenderCanvases += RefreshPosition;
    }

    private void OnDisable()
    {
        Canvas.willRenderCanvases -= RefreshPosition;
        if (hpCanvasGroup != null) hpCanvasGroup.alpha = 0;
    }

    // CinemachineBrain 也在 LateUpdate 更新相机。绘制 UI 前再投影，
    // 避免副本首帧使用相机切换前的朝向，并覆盖本帧新创建的血条。
    private void RefreshPosition()
    {
        if (hpCanvasGroup == null)
        {
            return;
        }

        Camera worldCamera = Camera.main;
        if (Trans_HpRoot == null || !Trans_HpRoot.gameObject.activeInHierarchy || worldCamera == null)
        {
            hpCanvasGroup.alpha = 0;
            return;
        }

        Vector3 screenPos = worldCamera.WorldToScreenPoint(Trans_HpRoot.position);
        // 相机后方的点也会投影到屏幕，必须先检查深度。
        bool isVisible = screenPos.z >= worldCamera.nearClipPlane;
        hpCanvasGroup.alpha = isVisible ? 1 : 0;
        if (isVisible)
        {
            Rect_hp.anchoredPosition = screenPos * scaleRate;
        }
        // 只隐藏绘制，保留更新，以便目标回到视角前方时恢复显示。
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
