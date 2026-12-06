using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FubenSys : SystemRoot
{
    private static FubenSys instance = null;
    public static FubenSys Instance => instance;

    public FubenWnd fubenWnd;
    public override void InitSys()
    {
        base.InitSys();
        instance = this;
        PECommon.Log("Init FubenSys...");
    }
    public void EnterFuben()
    {
        SetFubenWndState(true);
    }
    public void SetFubenWndState(bool isActive = true)
    {
        fubenWnd.SetWndState(isActive);
    }

    public void RspFBFight(GameMsg gameMsg)
    {
        GameRoot.Instance.SetPlayerDataByFBStart(gameMsg.rspFBFight);
        MainCitySys.Instance.mainCityWnd.SetWndState(false);
        SetFubenWndState(false);
        BattleSys.Instance.StartBattle(gameMsg.rspFBFight.FBid);
    }
}
