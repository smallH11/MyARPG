using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StrongWnd : WindowRoot
{
    public Image Img_Icon;
    public Text Text_Level;
    public Transform Trans_starlvFath;
    public Text Text_hp1;
    public Text Text_hp2;
    public Text Text_hurt1;
    public Text Text_hurt2;
    public Text Text_defend1;
    public Text Text_defend2;
    public Image Img_jian1;
    public Image Img_jian2;
    public Image Img_jian3;
    public Transform Trans_NeedFath;
    public Text Text_NeedLevel;
    public Text Text_NeedCoin;
    public Text Text_NeedCrystal;
    public Text Text_CurCoin;


    public Transform Trans_LeftBtnGroup;
    private Image[] Img_Leftbtns = new Image[6];
    private int curIndex = 0;
    private PlayerData playerData;
    private StrongCfg nextLevelStrongCfg;

    protected override void InitWnd()
    {
        base.InitWnd();

        playerData = GameRoot.Instance.PlayerData;
        RegClickEvt();
        OnClick_LeftBtn(curIndex);
    }

    private void RegClickEvt()
    {
        for (int i = 0; i < Trans_LeftBtnGroup.childCount; i++)
        {
            Image img = Trans_LeftBtnGroup.GetChild(i).GetComponent<Image>();
            OnClick(img.gameObject, (object obj) =>
            {
                audioSvc.PlayUIMusic(Constants.UIClickBtn);
                OnClick_LeftBtn((int)obj);
            }, i);
            Img_Leftbtns[i] = img;
        }
    }

    private void OnClick_LeftBtn(int index)
    {
        PECommon.Log("Click Item:" + index);
        curIndex = index;
        for (int i = 0; i < Img_Leftbtns.Length; i++)
        {
            Transform curTrans = Img_Leftbtns[i].transform;
            if (i == curIndex)
            {
                SetSprite(Img_Leftbtns[i], PathDefine.ItemArrorBG);
                curTrans.localPosition = new Vector3(10, curTrans.localPosition.y, 0);
                curTrans.GetComponent<RectTransform>().sizeDelta = new Vector2(319, 128);
            }
            else
            {
                SetSprite(Img_Leftbtns[i], PathDefine.ItemPlatBG);
                curTrans.localPosition = new Vector3(3, curTrans.localPosition.y, 0);
                curTrans.GetComponent<RectTransform>().sizeDelta = new Vector2(285, 106);
            }
        }
        RefreshItem();
    }
    private void RefreshItem()
    {
        switch (curIndex)
        {
            case 0:
                SetSprite(Img_Icon, PathDefine.ItemToukui);
                break;
            case 1:
                SetSprite(Img_Icon, PathDefine.ItemBody);
                break;
            case 2:
                SetSprite(Img_Icon, PathDefine.ItemYaobu);
                break;
            case 3:
                SetSprite(Img_Icon, PathDefine.ItemHand);
                break;
            case 4:
                SetSprite(Img_Icon, PathDefine.ItemLeg);
                break;
            case 5:
                SetSprite(Img_Icon, PathDefine.ItemFoot);
                break;
        }
        int curLevel = playerData.strongArr[curIndex];
        SetText(Text_Level, curLevel + "星级");
        for (int i = 0; i < Trans_starlvFath.childCount; i++)
        {
            Image img = Trans_starlvFath.GetChild(i).GetComponent<Image>();
            if (i < curLevel)
            {
                SetSprite(img, PathDefine.SpStar2);
            }
            else
            {
                SetSprite(img, PathDefine.SpStar1);
            }
        }

        int nextLevel = curLevel + 1;
        int hp1 = resSvc.GetStrongAddPreLevel(curIndex, nextLevel, 1);
        int hurt1 = resSvc.GetStrongAddPreLevel(curIndex, nextLevel, 2);
        int defend1 = resSvc.GetStrongAddPreLevel(curIndex, nextLevel, 3);

        SetText(Text_hp1, "生命 +" + hp1);
        SetText(Text_hurt1, "伤害 +" + hurt1);
        SetText(Text_defend1, "防御 +" + defend1);

        nextLevelStrongCfg = resSvc.GetStrongCfg(curIndex, nextLevel);
        if (nextLevelStrongCfg != null)
        {
            SetActive(Text_hp2);
            SetActive(Text_hurt2);
            SetActive(Text_defend2);

            SetActive(Trans_NeedFath);
            SetActive(Img_jian1);
            SetActive(Img_jian2);
            SetActive(Img_jian3);

            SetText(Text_hp2, "强化后 +" + nextLevelStrongCfg.addhp);
            SetText(Text_hurt2, "+" + nextLevelStrongCfg.addhurt);
            SetText(Text_defend2, "+" + nextLevelStrongCfg.adddef);

            SetText(Text_NeedLevel, "需要等级：" + nextLevelStrongCfg.minlv);
            SetText(Text_NeedCoin, "需要消耗：      " + nextLevelStrongCfg.coin);

            SetText(Text_NeedCrystal, nextLevelStrongCfg.crystal + "/" + playerData.crystal);
        }
        else
        {
            SetActive(Text_hp2, false);
            SetActive(Text_hurt2, false);
            SetActive(Text_defend2, false);

            SetActive(Trans_NeedFath, false);
            SetActive(Img_jian1, false);
            SetActive(Img_jian2, false);
            SetActive(Img_jian3, false);
        }

        SetText(Text_CurCoin, playerData.coin);
    }

    public void OnClick_CloseBtn()
    {
        SetWndState(false);
    }

    public void OnClick_StrongBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        if (playerData.strongArr[curIndex] < 10)
        {
            if (playerData.lv < nextLevelStrongCfg.minlv)
            {
                GameRoot.AddTips("角色等级不够");
                return;
            }
            if (playerData.coin < nextLevelStrongCfg.coin)
            {
                GameRoot.AddTips("金币数量不够");
                return;
            }
            if (playerData.crystal < nextLevelStrongCfg.crystal)
            {
                GameRoot.AddTips("水晶不够");
                return;
            }

            GameMsg msg = new GameMsg
            {
                cmd = (int)CMD.ReqStrong,
                reqStrong = new ReqStrong
                {
                    pos = curIndex
                }
            };
            netSvc.SendMsg(msg);
        }
        else
        {
            GameRoot.AddTips("星级已经升满");
        }
    }
    public void UpdateUI()
    {
        audioSvc.PlayUIMusic(Constants.FBItemEnter);
        OnClick_LeftBtn(curIndex);
    }
}
