using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum FBEndType { None, Pause, Win, Lose }

public class BattleEndWnd : WindowRoot
{
    public Transform Trans_Reward;
    public Button Btn_Sure, Btn_Exit, Btn_Close;
    public Text Text_time, Text_hp, Text_reward;
    public Animation Anim_reward;
    public Text Text_Title, Text_Subtitle, Text_Hint, Text_StateMark, Text_StateMessage;
    public Text Text_Coin, Text_Exp, Text_Crystal;
    public Transform Trans_Stats, Trans_Emblem;
    public CanvasGroup PanelGroup;
    private FBEndType endType = FBEndType.None;
    private int fbid, costtime, resthp;
    private Coroutine reveal;
    public bool IsPause => endType == FBEndType.Pause;

    protected override void InitWnd() { base.InitWnd(); RefreshUI(); }

    public void RefreshUI()
    {
        MapCfg cfg = endType == FBEndType.Win ? resSvc.GetMapCfgData(fbid) : null;
        ApplyPresentation(endType, cfg, costtime, resthp);
        if (reveal != null) StopCoroutine(reveal);
        if (PanelGroup != null) reveal = StartCoroutine(RevealPanel());
        if (endType == FBEndType.Win) audioSvc.PlayUIMusic(Constants.FBLogoEnter);
        else if (endType == FBEndType.Lose) audioSvc.PlayUIMusic(Constants.FBLose);
    }

    // Shared by runtime and editor visual checks without starting networking.
    public void ApplyPresentation(FBEndType type, MapCfg cfg, int seconds, int hp)
    {
        bool win = type == FBEndType.Win;
        bool pause = type == FBEndType.Pause;
        Trans_Reward.gameObject.SetActive(win);
        if (Trans_Stats) Trans_Stats.gameObject.SetActive(win);
        if (Trans_Emblem) Trans_Emblem.gameObject.SetActive(win);
        if (Text_StateMark) { Text_StateMark.gameObject.SetActive(!win); Text_StateMark.text = pause ? "休" : "战"; }
        if (Text_StateMessage) { Text_StateMessage.gameObject.SetActive(!win); Text_StateMessage.text = pause ? "准备好后，继续前行\n\n继续战斗将返回当前进度" : "胜负只是旅途的一程\n\n强化装备，迎接下一次交锋"; }
        Btn_Sure.gameObject.SetActive(win || pause);
        Btn_Exit.gameObject.SetActive(true);
        Btn_Close.gameObject.SetActive(pause);
        if (Text_Title) Text_Title.text = win ? "挑战成功" : pause ? "稍作休整" : "挑战未竟";
        if (Text_Subtitle) Text_Subtitle.text = win ? (cfg != null ? cfg.mapName + "  ·  关卡完成" : "关卡完成") : pause ? "旅途暂歇，剑心不息" : "整备之后，再赴征途";
        if (Text_Hint) Text_Hint.text = win ? "奖励已结算至背包" : pause ? "战斗已暂停" : "返回主城提升实力，再来挑战";
        Btn_Sure.GetComponentInChildren<Text>(true).text = pause ? "继续战斗" : "继续挑战";
        Btn_Exit.GetComponentInChildren<Text>(true).text = "返回主城";
        var exitRect = Btn_Exit.GetComponent<RectTransform>();
        exitRect.anchoredPosition = new Vector2(win || pause ? -12 : 180, -298);
        Text_time.text = string.Format("{0:00}:{1:00}", Mathf.Max(0, seconds) / 60, Mathf.Max(0, seconds) % 60);
        Text_hp.text = Mathf.Max(0, hp).ToString("N0");
        if (Text_Coin) Text_Coin.text = cfg != null ? "+ " + cfg.coin.ToString("N0") : "—";
        if (Text_Exp) Text_Exp.text = cfg != null ? "+ " + cfg.exp.ToString("N0") : "—";
        if (Text_Crystal) Text_Crystal.text = cfg != null ? "+ " + cfg.crystal.ToString("N0") : "—";
        if (PanelGroup) { PanelGroup.alpha = 1; PanelGroup.interactable = true; PanelGroup.blocksRaycasts = true; }
    }

    private IEnumerator RevealPanel()
    {
        PanelGroup.interactable = false;
        float elapsed = 0;
        while (elapsed < .24f)
        {
            elapsed += Time.unscaledDeltaTime;
            PanelGroup.alpha = Mathf.SmoothStep(0, 1, elapsed / .24f);
            yield return null;
        }
        PanelGroup.alpha = 1;
        PanelGroup.interactable = true;
        reveal = null;
    }
    private void OnDisable()
    {
        if (reveal != null) StopCoroutine(reveal);
        reveal = null;
        if (PanelGroup) PanelGroup.alpha = 1;
    }
    public void SetWndType(FBEndType type) { endType = type; }
    public void SetBattleEndData(int id, int seconds, int hp) { fbid = id; costtime = seconds; resthp = hp; }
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
        if (IsPause) { OnClick_Close(); return; }
        OnClick_Exit();
        FubenSys.Instance.EnterFuben();
    }
}
