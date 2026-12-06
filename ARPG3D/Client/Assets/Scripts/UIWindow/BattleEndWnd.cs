using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public enum FBEndType
{
    None,
    Pause,
    Win,
    Lose,

}

public class BattleEndWnd : WindowRoot
{
    public Transform Trans_Reward;
    public Button Btn_Sure;
    public Button Btn_Exit;
    public Button Btn_Close;
    public Text Text_time;
    public Text Text_hp;
    public Text Text_reward;
    public Animation Anim_reward;

    private FBEndType endType = FBEndType.None;
    public bool IsPause => endType == FBEndType.Pause;
    protected override void InitWnd()
    {
        base.InitWnd();

        RefreshUI();
    }

    public void RefreshUI()
    {
        switch (endType)
        {
            case FBEndType.Pause:
                SetActive(Trans_Reward, false);
                SetActive(Btn_Close.gameObject, true);
                SetActive(Btn_Exit.gameObject, true);
                break;
            case FBEndType.Win:
                SetActive(Trans_Reward, false);
                SetActive(Btn_Exit.gameObject, false);
                SetActive(Btn_Close.gameObject, false);

                MapCfg cfg = resSvc.GetMapCfgData(fbid);
                int min = costtime / 60;
                int sec = costtime % 60;
                int coin = cfg.coin;
                int exp = cfg.exp;
                int crystal = cfg.crystal;
                SetText(Text_time, "通关时间：" + min + ":" + sec);
                SetText(Text_hp, "剩余血量：" + resthp);
                SetText(Text_reward, "关卡奖励：" + Constants.Color(coin + "金币", TxtColor.Green) + Constants.Color(exp + "经验", TxtColor.Yellow) + Constants.Color(crystal + "水晶", TxtColor.Blue));
               
                timerSvc.AddTimeTask((int tid) => {
                    SetActive(Trans_Reward);
                    Anim_reward.Play();
                    timerSvc.AddTimeTask((int tid1) => {
                        audioSvc.PlayUIMusic(Constants.FBItemEnter);
                        timerSvc.AddTimeTask((int tid2) => {
                            audioSvc.PlayUIMusic(Constants.FBItemEnter);
                            timerSvc.AddTimeTask((int tid3) => {
                                audioSvc.PlayUIMusic(Constants.FBItemEnter);
                                timerSvc.AddTimeTask((int tid5) => {
                                    audioSvc.PlayUIMusic(Constants.FBLogoEnter);
                                }, 300);
                            }, 270);
                        }, 270);
                    }, 325);
                }, 1000);
                break;
            case FBEndType.Lose:
                SetActive(Trans_Reward, false);
                SetActive(Btn_Close.gameObject, false);
                SetActive(Btn_Exit.gameObject, true);
                audioSvc.PlayUIMusic(Constants.FBLose);
                break;
        }
    }

    public void SetWndType(FBEndType fendType)
    {
        endType = fendType;
    }

    public void OnClick_Close()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        BattleSys.Instance.battleMgr.isPauseGame = false;
        SetWndState(false);
    }

    public void OnClick_Exit()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        MainCitySys.Instance.EnterMainCity(restoreReturnPoint: true);
        BattleSys.Instance.DestroyBattle();
    }
    public void OnClick_Sure()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        MainCitySys.Instance.EnterMainCity(restoreReturnPoint: true);
        BattleSys.Instance.DestroyBattle();
        //打开副本界面
        FubenSys.Instance.EnterFuben();
    }
    private int fbid;
    private int costtime;
    private int resthp;
    public void SetBattleEndData(int fbid, int costtime, int resthp)
    {
        this.fbid = fbid;
        this.costtime = costtime;
        this.resthp = resthp;
    }
}
