using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GuideWnd : WindowRoot
{
    public Text Text_Name;
    public Text Text_Content;
    public Image Img_Icon;

    private AutoGuideCfg curAutoGuideCfg;
    private PlayerData playerData;
    private string[] dialogArr;
    private int index;
    protected override void InitWnd()
    {
        base.InitWnd();

        curAutoGuideCfg = MainCitySys.Instance.GetAutoGuideCfg();
        playerData = GameRoot.Instance.PlayerData;

        dialogArr = curAutoGuideCfg.dialogArr.Split('#');
        index = 1;

        SetTalk();
    }

    private void SetTalk()
    {
        string[] talkArr = dialogArr[index].Split('|');
        if (talkArr[0] == "0")
        {
            //自己
            SetSprite(Img_Icon, PathDefine.SelfIcon);
            SetText(Text_Name, playerData.name);
        }
        else
        {
            //对话NPC
            switch (curAutoGuideCfg.npcID)
            {
                case 0:
                    SetSprite(Img_Icon, PathDefine.WiseManIcon);
                    SetText(Text_Name, "露西亚");
                    break;
                case 1:
                    SetSprite(Img_Icon, PathDefine.GeneralIcon);
                    SetText(Text_Name, "神威");
                    break;
                case 2:
                    SetSprite(Img_Icon, PathDefine.ArtisanIcon);
                    SetText(Text_Name, "艾拉");
                    break;
                case 3:
                    SetSprite(Img_Icon, PathDefine.TraderIcon);
                    SetText(Text_Name, "渡边");
                    break;
                default:
                    SetSprite(Img_Icon, PathDefine.GuideIcon);
                    SetText(Text_Name, "青芸");
                    break;
            }
        }

        //Img_Icon.SetNativeSize();
        SetText(Text_Content, talkArr[1].Replace("$name", playerData.name));
    }
    public void ClickNextBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);

        index += 1;
        if (index == dialogArr.Length)
        {
            //待实现 发送任务引导完成信息
            GameMsg msg = new GameMsg
            {
                cmd = (int)CMD.ReqGuide,
                reqGuide = new ReqGuide
                {
                    guideid = curAutoGuideCfg.ID
                }
            };
            netSvc.SendMsg(msg);
            SetWndState(false);
        }
        else
        {
            SetTalk();
        }
    }
}
