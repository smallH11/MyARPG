using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleSys : SystemRoot
{
    private static BattleSys instance = null;
    public static BattleSys Instance => instance;

    public PlayerCtrlWnd playerCtrlWnd;
    public BattleEndWnd battleEndWnd;

    public BattleMgr battleMgr;

    private int fbid;
    private double startTime;

    public override void InitSys()
    {
        base.InitSys();
        instance = this;
        PECommon.Log("Init BattleSys...");
    }

    public void StartBattle(int mapid)
    {
        // 仅在成功进入副本后、主城即将卸载前记录返回位置。
        MainCitySys.Instance.SaveReturnPoint();
        fbid = mapid;
        GameObject obj = new GameObject
        {
            name = "BattleRoot"
        };
        obj.transform.SetParent(GameRoot.Instance.transform);
        battleMgr = obj.AddComponent<BattleMgr>();

        battleMgr.Init(mapid, () =>
        {
            startTime = timerSvc.GetNowTime();
        });

        SetPlayerCtrlWndState(true);
        playerCtrlWnd.ResetCDTime();
    }

    public void SetPlayerCtrlWndState(bool isActive = true)
    {
        playerCtrlWnd.SetWndState(isActive);
    }
    public void SetBattleEndWndState(FBEndType endType, bool isActive = true)
    {
        battleEndWnd.SetWndType(endType);
        battleEndWnd.SetWndState(isActive);
    }
    public void DestroyBattle()
    {
        SetPlayerCtrlWndState(false);
        SetBattleEndWndState(FBEndType.None, false);
        GameRoot.Instance.dynamicWnd.RemoveAllHpItemInfo();
        Destroy(battleMgr.gameObject);
    }


    public void SetMoveDir(Vector2 dir)
    {
        if (battleMgr != null) battleMgr.SetSelfPlayerMoveDir(dir);
    }

    public void ReqReleaseSkill(int index)
    {
        battleMgr.ReqReleaseSkill(index);
    }
    public Vector2 GetDirInput()
    {
        return PlayerInputController.Instance != null
            ? PlayerInputController.Instance.MoveInput : Vector2.zero;
    }

    public void EndBattle(bool isWin, int restHp)
    {
        playerCtrlWnd.SetWndState(false);
        GameRoot.Instance.dynamicWnd.RemoveAllHpItemInfo();

        if (isWin)
        {
            if(battleMgr.entitySelfPlayer != null)
            {
                battleMgr.entitySelfPlayer.Idle();
            }
            double endTime = timerSvc.GetNowTime();
            //发送结算战斗请求
            //待实现
            GameMsg msg = new GameMsg
            {
                cmd = (int)CMD.ReqFBFightEnd,
                reqFBFightEnd = new ReqFBFightEnd
                {
                    win = isWin,
                    fbid = fbid,
                    resthp = restHp,
                    costtime = (int)((endTime - startTime) / 1000)
                }
            };

            netSvc.SendMsg(msg);
        }
        else
        {
            SetBattleEndWndState(FBEndType.Lose, true);
        }
    }

    public void RspFBFightEnd(GameMsg msg)
    {
        RspFBFightEnd data = msg.rspFBFightEnd;
        GameRoot.Instance.SetPlayerDataByFBEnd(data);

        battleEndWnd.SetBattleEndData(data.fbid, data.costtime, data.resthp);
        SetBattleEndWndState(FBEndType.Win);
    }
}
