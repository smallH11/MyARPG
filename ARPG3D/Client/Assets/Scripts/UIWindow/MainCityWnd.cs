using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainCityWnd : WindowRoot
{
    public Text text_FightPower;
    public Text text_Power;
    public Text text_Level;
    public Text text_Name;
    public Text text_Exp;

    public Image Img_PowerSlider;

    public Text Text_AutoGuide;

    // 旧十段经验条引用，保留供回溯。
    // public Transform Trans_Exp;
    public Image Img_ExpSlider;

    private AutoGuideCfg curAutoGuideCfg;
    protected override void InitWnd()
    {
        base.InitWnd();

        RefreshUI();

    }

    //初始化UI
    public void 
        RefreshUI()
    {
        PlayerData playerData = GameRoot.Instance.PlayerData;
        SetText(text_FightPower, PECommon.GetFightByProps(playerData));
        SetText(text_Power, playerData.power + "/" + PECommon.GetPowerLimit(playerData.lv));
        Img_PowerSlider.fillAmount = playerData.power * 1.0f / PECommon.GetPowerLimit(playerData.lv);
        SetText(text_Level, playerData.lv);
        SetText(text_Name, playerData.name);

        int expUpVal = PECommon.GetExpUpValByLv(playerData.lv);
        float expProgress = expUpVal > 0 ? Mathf.Clamp01(playerData.exp * 1.0f / expUpVal) : 0f;
        Img_ExpSlider.fillAmount = expProgress;
        SetText(text_Exp, (int)(expProgress * 100) + "%");

        /* 旧十段经验条逻辑，保留供回溯。
        int expPrgVal = (int)(playerData.exp * 1.0f / PECommon.GetExpUpValByLv(playerData.lv) * 100);
        SetText(text_Exp, expPrgVal + "%");
        int index = expPrgVal / 10;

        //计算经验值条量
        GridLayoutGroup grid = Trans_Exp.GetComponent<GridLayoutGroup>();
        float globalRate = 1.0F * Constants.ScreenStandardHeight / Screen.height;
        float screenWidth = Screen.width * globalRate;
        float width = (screenWidth - 209) / 10;

        grid.cellSize = new Vector2(width, 20);

        for (int i = 0; i < Trans_Exp.childCount; i++)
        {
            Image img = Trans_Exp.GetChild(i).GetComponent<Image>();
            if (i < index)
            {
                img.fillAmount = 1;
            }
            else if (i == index)
            {
                img.fillAmount = expPrgVal % 10 * 1.0f / 10;
            }
            else
            {
                img.fillAmount = 0;
            }
        }


        */

        curAutoGuideCfg = resSvc.GetAutoGuideCfg(playerData.guideid);
        if (curAutoGuideCfg != null)
        {
            SetGuideTaskHead(curAutoGuideCfg.npcID);
        }
        else
        {
            SetGuideTaskHead(-1);
        }
    }
    public void SetGuideTaskHead(int npcId)
    {
       Text autoGuideText = Text_AutoGuide.GetComponent<Text>();
        switch (npcId)
        {
            case Constants.NPCWiseMan:
                autoGuideText.text = "找到露西亚，与她交谈，了解她近日的烦恼。";
                break;
            case Constants.NPCGeneral:
                autoGuideText.text = "前往神威所在之处，与他聊聊，听听他有什么新发现。";
                break;
            case Constants.NPCArtisan:
                autoGuideText.text = "拜访艾拉，与她交谈，了解她正在筹备的计划。";
                break;
            case Constants.NPCTrader:
                autoGuideText.text = "找到渡边，与他交谈，打听附近发生的异闻。";
                break;
            default:
                autoGuideText.text = "青芸";
                break;
        }
    }

    public void OnClick_HeadBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenInfoWnd();
    }
    public void OnClick_AutoGuide()
    {
        if(curAutoGuideCfg!= null)
        {
            MainCitySys.Instance.RunAutoGuide(curAutoGuideCfg);
        }
        else
        {
            GameRoot.AddTips("更多引导任务，正在开发中...");
        }

    }
    public void OnClick_StrongWnd()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenStrongWnd();
    }

    public void OnClick_ChatBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenChatWnd();
    }
    public void OnClick_ShopBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenShopWnd();
    }
    public void OnClick_MakeCoinBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenMakeWnd();
    }
    public void OnClick_TaskBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenTaskWnd();
    }
    public void OnClick_FubenBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.EnterFuben();
    }


}
