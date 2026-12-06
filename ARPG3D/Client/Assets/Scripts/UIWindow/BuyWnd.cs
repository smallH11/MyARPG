using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuyWnd : WindowRoot
{
    public Text Text_Buy;
    public Button Btn_Sure;

    private int buyType; //1:体力  2:金币

    public void SetBuyType(int type)
    {
        buyType = type;
    }
    protected override void InitWnd()
    {
        base.InitWnd();
        Btn_Sure.interactable = true;
        RefreshUI();
    }

    public void RefreshUI()
    {
        switch (buyType)
        {
            case 1:
                SetText(Text_Buy, "是否花费" + Constants.Color("10钻石", TxtColor.Red) + "购买" + Constants.Color("100体力", TxtColor.Green) + "?");
                break;
            case 2:
                SetText(Text_Buy, "是否花费" + Constants.Color("10钻石", TxtColor.Red) + "购买" + Constants.Color("1000金币", TxtColor.Green) + "?");
                break;
        }

    }
    public void OnClick_CloseBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        SetWndState(false);
    }

    public void OnClick_SureBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        GameMsg gameMsg = new GameMsg
        {
            cmd = (int)CMD.ReqBuy,
            reqBuy = new ReqBuy
            {
                type = buyType,
                cost = 10
            }
        };
        netSvc.SendMsg(gameMsg);
        Btn_Sure.interactable = false;
    }
}
