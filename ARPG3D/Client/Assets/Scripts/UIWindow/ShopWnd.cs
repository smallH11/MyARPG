using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopWnd : WindowRoot
{
    public Text Text_CurCrystal;
    private PlayerData playerData;
    protected override void InitWnd()
    {
        base.InitWnd();

        playerData = GameRoot.Instance.PlayerData;
        RefreshUI();
    }
    public void RefreshUI()
    {
        Text_CurCrystal.text = playerData.diamond.ToString();
    }
    public void OnClick_CloseBtn()
    {
        SetWndState(false);
    }
    public void OnClick_BuyPowerBtn()
    {
        audioSvc.PlayUIMusic(Constants.UIOpenPage);
        MainCitySys.Instance.OpenBuyWnd(1);
    }
}
