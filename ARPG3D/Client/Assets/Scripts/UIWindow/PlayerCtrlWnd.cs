using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerCtrlWnd : WindowRoot
{
    public Text text_Level;
    public Text text_Name;
    public Text text_Exp;

    // 旧十段经验条引用，保留供回溯。
    // public Transform Trans_Exp;
    public Image Img_ExpSlider;

    public Image Img_CDSkill1;
    public Text Text_CDSkill1;
    private float CDTimeSkill1;
    private bool isCDSkill1 = false;
    private float overImgCDTimeSkill1 = 0;
    private int curCDTimeSkill1 = 0;
    private float overTextCDTimeSkill1 = 0;


    public Image Img_CDSkill2;
    public Text Text_CDSkill2;
    private float CDTimeSkill2;
    private bool isCDSkill2 = false;
    private float overImgCDTimeSkill2 = 0;
    private int curCDTimeSkill2 = 0;
    private float overTextCDTimeSkill2 = 0;


    public Image Img_CDSkill3;
    public Text Text_CDSkill3;
    private float CDTimeSkill3;
    private bool isCDSkill3 = false;
    private float overImgCDTimeSkill3 = 0;
    private int curCDTimeSkill3 = 0;
    private float overTextCDTimeSkill3 = 0;


    public Text Text_SelfHp;
    public Image Img_SelfHp;
    private int HpSum;

    protected override void InitWnd()
    {
        base.InitWnd();

        HpSum = GameRoot.Instance.PlayerData.hp;
        SetText(Text_SelfHp, HpSum + "/" + HpSum);
        Img_SelfHp.fillAmount = 1;

        InstallKeyHints();

        SetBossHPBarState(false);

        CDTimeSkill1 = resSvc.GetSkillCfg(101).cdTime / 1000f;
        CDTimeSkill2 = resSvc.GetSkillCfg(102).cdTime / 1000f;
        CDTimeSkill3 = resSvc.GetSkillCfg(103).cdTime / 1000f;

        ResetCDTime();
        RefreshUI();
    }

    private void InstallKeyHints()
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            string hint;
            switch (button.name)
            {
                case "Btn_Skill0": hint = "LMB"; break;
                case "Btn_Skill1": hint = "1"; break;
                case "Btn_Skill2": hint = "2"; break;
                case "Btn_Skill3": hint = "3"; break;
                default: continue;
            }
            // 这些按钮现在仅用于战斗界面状态提示，不再额外接收战斗操作输入。
            button.transition = Selectable.Transition.None;
            button.interactable = false;
            if (button.transform.Find("KeyHint") != null) continue;
            GameObject label = new GameObject("KeyHint", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Outline));
            label.transform.SetParent(button.transform, false);
            RectTransform rect = (RectTransform)label.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0);
            rect.anchoredPosition = new Vector2(0, 12);
            rect.sizeDelta = new Vector2(70, 26);
            Text text = label.GetComponent<Text>();
            text.font = Text_CDSkill1.font;
            text.fontSize = 20;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            text.text = hint;
            label.GetComponent<Outline>().effectColor = Color.black;
        }
    }

    public void RefreshUI()
    {
        PlayerData playerData = GameRoot.Instance.PlayerData;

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
    }

    private void Update()
    {
        float delta = Time.deltaTime;
        if (isCDSkill1)
        {
            overImgCDTimeSkill1 += delta;
            if (overImgCDTimeSkill1 >= CDTimeSkill1)
            {
                isCDSkill1 = false;
                SetActive(Img_CDSkill1, false);
                overImgCDTimeSkill1 = 0;
            }
            else
            {
                Img_CDSkill1.fillAmount = 1 - overImgCDTimeSkill1 / CDTimeSkill1;
            }

            overTextCDTimeSkill1 += delta;
            if (overTextCDTimeSkill1 >= 1)
            {
                overTextCDTimeSkill1 -= 1;
                curCDTimeSkill1 -= 1;
                SetText(Text_CDSkill1, curCDTimeSkill1);
            }
        }

        if (isCDSkill2)
        {
            overImgCDTimeSkill2 += delta;
            if (overImgCDTimeSkill2 >= CDTimeSkill2)
            {
                isCDSkill2 = false;
                SetActive(Img_CDSkill2, false);
                overImgCDTimeSkill2 = 0;
            }
            else
            {
                Img_CDSkill2.fillAmount = 1 - overImgCDTimeSkill2 / CDTimeSkill2;
            }

            overTextCDTimeSkill2 += delta;
            if (overTextCDTimeSkill2 >= 1)
            {
                overTextCDTimeSkill2 -= 1;
                curCDTimeSkill2 -= 1;
                SetText(Text_CDSkill2, curCDTimeSkill2);
            }
        }
        if (isCDSkill3)
        {
            overImgCDTimeSkill3 += delta;
            if (overImgCDTimeSkill3 >= CDTimeSkill3)
            {
                isCDSkill3 = false;
                SetActive(Img_CDSkill3, false);
                overImgCDTimeSkill3 = 0;
            }
            else
            {
                Img_CDSkill3.fillAmount = 1 - overImgCDTimeSkill3 / CDTimeSkill3;
            }

            overTextCDTimeSkill3 += delta;
            if (overTextCDTimeSkill3 >= 1)
            {
                overTextCDTimeSkill3 -= 1;
                curCDTimeSkill3 -= 1;
                SetText(Text_CDSkill3, curCDTimeSkill3);
            }
        }

        if (transBossHPBar.gameObject.activeSelf)
        {
            BlendBossHP();
            Img_HpYellow.fillAmount = currentPrg;
        }
    }
    public void ClickNormalAtk()
    {
        if (PlayerInputController.Instance != null && PlayerInputController.Instance.CanAttack)
            BattleSys.Instance.ReqReleaseSkill(0);
    }
    public void ClickSkill1Atk()
    {
        if (isCDSkill1 == false && PlayerInputController.Instance != null && PlayerInputController.Instance.CanAttack && CanRlsSkill())
        {
            BattleSys.Instance.ReqReleaseSkill(1);
            isCDSkill1 = true;
            overImgCDTimeSkill1 = 0;
            overTextCDTimeSkill1 = 0;
            Img_CDSkill1.fillAmount = 1;
            SetActive(Img_CDSkill1, true);
            curCDTimeSkill1 = (int)CDTimeSkill1;
            SetText(Text_CDSkill1, curCDTimeSkill1);
        }
    }
    public void ClickSkill2Atk()
    {
        if (isCDSkill2 == false && PlayerInputController.Instance != null && PlayerInputController.Instance.CanAttack && CanRlsSkill())
        {
            BattleSys.Instance.ReqReleaseSkill(2);
            isCDSkill2 = true;
            overImgCDTimeSkill2 = 0;
            overTextCDTimeSkill2 = 0;
            Img_CDSkill2.fillAmount = 1;
            SetActive(Img_CDSkill2, true);
            curCDTimeSkill2 = (int)CDTimeSkill2;
            SetText(Text_CDSkill2, curCDTimeSkill2);
        }
    }
    public void ClickSkill3Atk()
    {
        if (isCDSkill3 == false && PlayerInputController.Instance != null && PlayerInputController.Instance.CanAttack && CanRlsSkill())
        {
            BattleSys.Instance.ReqReleaseSkill(3);
            isCDSkill3 = true;
            overImgCDTimeSkill3 = 0;
            overTextCDTimeSkill3 = 0;
            Img_CDSkill3.fillAmount = 1;
            SetActive(Img_CDSkill3, true);
            curCDTimeSkill3 = (int)CDTimeSkill3;
            SetText(Text_CDSkill3, curCDTimeSkill3);
        }
    }

    public void Click_Head()
    {
        BattleSys.Instance.battleMgr.isPauseGame = true;
        BattleSys.Instance.SetBattleEndWndState(FBEndType.Pause, true);
    }

    public void SetSelfHPBarVal(int val)
    {
        SetText(Text_SelfHp, val + "/" + HpSum);
        Img_SelfHp.fillAmount = val * 1.0f / HpSum;
    }

    public bool CanRlsSkill()
    {
        return BattleSys.Instance.battleMgr.CanRlsSkill();
    }

    public Transform transBossHPBar;
    public Image Img_HpYellow;
    public Image Img_HpRed;

    private float currentPrg = 1f;
    private float targetPrg = 1f;
    public void SetBossHPBarState(bool state, float prg = 1)
    {
        SetActive(transBossHPBar, state);
        Img_HpRed.fillAmount = prg;
        Img_HpYellow.fillAmount = prg;
    }
    public void SetBossHPBarVal(int oldVal, int newVal, int sumVal)
    {
        currentPrg = oldVal * 1.0f / sumVal;
        targetPrg = newVal * 1.0f / sumVal;
        Img_HpRed.fillAmount = targetPrg;
    }
    private void BlendBossHP()
    {
        if (Mathf.Abs(currentPrg - targetPrg) < Constants.AccelerHPSpeed * Time.deltaTime)
        {
            currentPrg = targetPrg;
        }
        else if (currentPrg > targetPrg)
        {
            currentPrg -= Constants.AccelerHPSpeed * Time.deltaTime;
        }
        else
        {
            currentPrg += Constants.AccelerHPSpeed * Time.deltaTime;
        }
    }

    public void ResetCDTime()
    {
        isCDSkill1 = false;
        overTextCDTimeSkill1 = 0;
        curCDTimeSkill1 = 0;
        SetActive(Img_CDSkill1, false);
        overImgCDTimeSkill1 = 0;

        isCDSkill2 = false;
        overTextCDTimeSkill2 = 0;
        curCDTimeSkill2 = 0;
        SetActive(Img_CDSkill2, false);
        overImgCDTimeSkill2 = 0;

        isCDSkill3 = false;
        overTextCDTimeSkill3 = 0;
        curCDTimeSkill3 = 0;
        SetActive(Img_CDSkill3, false);
        overImgCDTimeSkill3 = 0;
    }

    public void ClickResetCfgs()
    {
        resSvc.ResetSkillCfgs();
    }
}
