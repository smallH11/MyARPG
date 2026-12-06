using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FubenWnd : WindowRoot
{
    public Button[] Btn_MapGroup;
    public Transform Trans_CurMapTip;

    private PlayerData playerData = null;
    protected override void InitWnd()
    {
        base.InitWnd();
        playerData = GameRoot.Instance.PlayerData;

        RefreshUI();
    }
    public void RefreshUI()
    {
        int fubenID = playerData.fuben;
        for (int i = 0; i < Btn_MapGroup.Length; i++)
        {
            if (i < fubenID % 10000)
            {
                SetActive(Btn_MapGroup[i].gameObject, true);
                if(i == fubenID % 10000 - 1)
                {
                    Trans_CurMapTip.SetParent(Btn_MapGroup[i].transform);
                    Trans_CurMapTip.localPosition = new Vector3(40, 130, 0);
                }
            }
            else
            {
                SetActive(Btn_MapGroup[i].gameObject, false);
            }

        }
    }
    public void OnClick_CurMap(int id)
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        int power = resSvc.GetMapCfgData(id).power;
        if(playerData.power < power)
        {
            GameRoot.AddTips("体力值不足");
        }
        else
        {
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.ReqFBFight,
                reqFBFight = new ReqFBFight
                {
                    FBid = id
                }
            };
            netSvc.SendMsg(gameMsg);
        }
    }
    public void OnClick_CloseBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        SetWndState(false);
    }
}
