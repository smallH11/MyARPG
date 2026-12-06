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
    public Image Img_Touch;
    public Image Img_DirBg;
    public Image Img_DirPoint;

    public Button Btn_AutoGuide;

    public Transform Trans_Exp;

    public Animation Anim_BtnMenu;
    private bool MenuState = true;

    private Vector2 defaultPos = Vector2.zero;
    private Vector2 startPos = Vector2.zero;
    private float pointDis;

    private AutoGuideCfg curAutoGuideCfg;
    protected override void InitWnd()
    {
        base.InitWnd();

        RefreshUI();

        defaultPos = Img_DirBg.transform.position;
        pointDis = (float)(Screen.height * 1.0 / Constants.ScreenStandardHeight * Constants.ScreenOPDis);
        SetActive(Img_DirPoint, false);

        RegisterTouchEvts();
    }

    //初始化UI
    public void RefreshUI()
    {
        PlayerData playerData = GameRoot.Instance.PlayerData;
        SetText(text_FightPower, PECommon.GetFightByProps(playerData));
        SetText(text_Power, playerData.power + "/" + PECommon.GetPowerLimit(playerData.lv));
        Img_PowerSlider.fillAmount = playerData.power * 1.0f / PECommon.GetPowerLimit(playerData.lv);
        SetText(text_Level, playerData.lv);
        SetText(text_Name, playerData.name);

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
        string path = "";
        Image image = Btn_AutoGuide.GetComponent<Image>();
        switch (npcId)
        {
            case Constants.NPCWiseMan:
                path = PathDefine.WiseManHead;
                break;
            case Constants.NPCGeneral:
                path = PathDefine.GeneralHead;
                break;
            case Constants.NPCArtisan:
                path = PathDefine.ArtisanHead;
                break;
            case Constants.NPCTrader:
                path = PathDefine.TraderHead;
                break;
            default:
                path = PathDefine.TaskHead;
                break;
        }
        SetSprite(image, path);
    }

    public void OnClick_MenuBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIExtenBtn);
        MenuState = !MenuState;
        AnimationClip clip = null;
        if (MenuState)
        {
            clip = Anim_BtnMenu.GetClip("Btn_OpenMenu");
        }
        else
        {
            clip = Anim_BtnMenu.GetClip("Btn_CloseMenu");
        }
        Anim_BtnMenu.Play(clip.name);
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
    public void OnClick_BuyPowerBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenBuyWnd(1);
    }
    public void OnClick_MakeCoinBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenBuyWnd(2);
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


    //摇杆
    public void RegisterTouchEvts()
    {
        OnClickDown(Img_Touch.gameObject, (PointerEventData evt) =>
        {
            startPos = evt.position;
            SetActive(Img_DirPoint, true);
            Img_DirBg.transform.position = evt.position;
        });

        OnClickUp(Img_Touch.gameObject, (PointerEventData evt) =>
        {
            Img_DirBg.transform.position = defaultPos;
            Img_DirPoint.transform.localPosition = Vector2.zero;
            SetActive(Img_DirPoint, false);
            MainCitySys.Instance.SetMoveDir(Vector2.zero);
        });

        OnDrag(Img_Touch.gameObject, (PointerEventData evt) =>
        {
            Vector2 dir = evt.position - startPos;
            float len = dir.magnitude;
            if (len > pointDis)
            {
                Vector2 clampDir = Vector2.ClampMagnitude(dir, pointDis);
                Img_DirPoint.transform.position = startPos + clampDir;
            }
            else
            {
                Img_DirPoint.transform.position = evt.position;
            }
            MainCitySys.Instance.SetMoveDir(dir.normalized);
        });
    }
}
