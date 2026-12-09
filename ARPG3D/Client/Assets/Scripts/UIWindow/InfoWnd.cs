using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InfoWnd : WindowRoot
{
    public Text Text_Exp;
    public Text Text_Power;
    public Text Text_Work;
    public Text Text_FightPower;
    public Text Text_HP;
    public Text Text_Hurt;
    public Text Text_Defend;

    public Text Text_Name;
    public Text Text_Level;

    public Text Text_hp;
    public Text Text_ad;
    public Text Text_ap;
    public Text Text_addef;
    public Text Text_apdef;
    public Text Text_dodge;
    public Text Text_pierce;
    public Text Text_critical;

    public Image Img_ExpSlider;
    public Image Img_PowerSlider;

    public RawImage RawImg_CharacterShow;

    public GameObject detailObj;
    public GameObject baseObj;
    public Text Text_DetailLevel;
    public Text Text_DetailFightPower;
    protected override void InitWnd()
    {
        base.InitWnd();
        ShowInfoTab(false);
        RefreshUI();

        RegTouchEvent();
    }

    public void RefreshUI()
    {
        PlayerData playerData = GameRoot.Instance.PlayerData;
        SetText(Text_Exp, playerData.exp + "/" + PECommon.GetExpUpValByLv(playerData.lv));
        Img_ExpSlider.fillAmount = playerData.exp * 1.0f / PECommon.GetExpUpValByLv(playerData.lv);
        SetText(Text_Power, playerData.power + "/" + PECommon.GetPowerLimit(playerData.lv));
        Img_PowerSlider.fillAmount = playerData.power * 1.0f / PECommon.GetPowerLimit(playerData.lv);

        //SetText(Text_Work, "暗夜刺客");
        SetText(Text_FightPower, PECommon.GetFightByProps(playerData));
        SetText(Text_HP, playerData.hp);
        SetText(Text_Hurt, playerData.ad + playerData.ap);
        SetText(Text_Defend, playerData.addef + playerData.apdef);

        SetText(Text_Name, playerData.name);
        SetText(Text_Level, "Lv."+ playerData.lv);

        SetText(Text_hp, playerData.hp);
        SetText(Text_ad, playerData.ad);
        SetText(Text_ap, playerData.ap);
        SetText(Text_addef, playerData.addef);
        SetText(Text_apdef, playerData.apdef);
        SetText(Text_dodge, playerData.dodge + "%");
        SetText(Text_pierce, playerData.pierce + "%");
        SetText(Text_critical, playerData.critical + "%");
        SetText(Text_DetailLevel, playerData.lv);
        SetText(Text_DetailFightPower, PECommon.GetFightByProps(playerData));
    }

    public void OnClick_CloseBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        MainCitySys.Instance.CloseInfoWnd();
    }
    public void OnClick_DetailBtn()
    {
        if (audioSvc != null) audioSvc.PlayUIMusic(Constants.UIClickBtn);
        ShowInfoTab(true);
    }
    public void OnClick_BaseBtn()
    {
        if (audioSvc != null) audioSvc.PlayUIMusic(Constants.UIClickBtn);
        ShowInfoTab(false);
    }
    private void ShowInfoTab(bool showDetail)
    {
        SetActive(baseObj, !showDetail);
        SetActive(detailObj, showDetail);
    }
    public void OnClick_CloseDetailBtn()
    {
        OnClick_BaseBtn();
    }


    private Vector2 startPos = Vector2.zero;
    public void RegTouchEvent()
    {
        OnClickDown(RawImg_CharacterShow.gameObject,(PointerEventData evt) =>
        {
            startPos = evt.position;
            MainCitySys.Instance.SetStartRotate();
        });
        OnDrag(RawImg_CharacterShow.gameObject, (PointerEventData evt) =>
        {
            float rotate = evt.position.x - startPos.x;
            MainCitySys.Instance.SetPlayerRotate(-rotate);
        });
    }

}
