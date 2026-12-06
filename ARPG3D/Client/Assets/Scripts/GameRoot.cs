using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameRoot : MonoBehaviour
{
    //单例模式
    private static GameRoot instance;
    public static GameRoot Instance => instance;

    //场景加载界面
    public LoadingWnd loadingWnd;
    //动态提示界面
    public DynamicWnd dynamicWnd;
    private void Start()
    {
        instance = this;
        //跨场景不移除
        DontDestroyOnLoad(this);

        //将所有UI界面隐藏（仅显示动态提示的父物体）
        ClearUIRoot();

        // Input and world-camera ownership persist across scene changes with GameRoot.
        gameObject.AddComponent<PlayerInputController>();

        //初始化
        Init();
    }
    private void Init()
    {
        //网络模块初始化
        NetSvc netSvc = GetComponent<NetSvc>();
        netSvc.InitSvc();

        //服务模块初始化
        ResSvc resSvc = GetComponent<ResSvc>();
        resSvc.InitSvc();

        //音乐模块初始化
        AudioSvc audioSvc = GetComponent<AudioSvc>();
        audioSvc.InitSvc();

        TimerSvc timerSvc = GetComponent<TimerSvc>();
        timerSvc.InitSvc();

        //业务系统初始化
        LoginSys loginSys = GetComponent<LoginSys>();
        loginSys.InitSys();

        MainCitySys mainCitySys = GetComponent<MainCitySys>();
        mainCitySys.InitSys();

        FubenSys fubenSys = GetComponent<FubenSys>();
        fubenSys.InitSys();

        BattleSys battleSys = GetComponent<BattleSys>();
        battleSys.InitSys();


        dynamicWnd.SetWndState();

        //进入登录场景并加载相应UI
        loginSys.EnterLogin();
    }

    //将所有UI界面隐藏（仅显示动态提示的父物体）
    private void ClearUIRoot()
    {
        Transform canvas = transform.Find("Canvas");
        for (int i = 0; i < canvas.childCount; i++)
        {
            canvas.GetChild(i).gameObject.SetActive(false);
        }
    }

    //添加动态消息
    public static void AddTips(string content)
    {
        Instance.dynamicWnd.AddTips(content);
    }

    private PlayerData playerData = null;
    public PlayerData PlayerData
    {
        get
        {
            return playerData;
        }
    }
    public void SetPlayerData(RspLogin data)
    {
        playerData = data.playerData;
    }
    public void SetPlayerName(string name)
    {
        playerData.name = name;
    }

    public void SetPlayerDataByGuide(RspGuide data)
    {
        PlayerData.coin = data.coin;
        PlayerData.lv = data.lv;
        PlayerData.exp = data.exp;
        PlayerData.guideid = data.guideid;
    }
    public void SetPlayerDataByStrong(RspStrong data)
    {
        PlayerData.coin = data.coin;
        PlayerData.crystal = data.crystal;
        PlayerData.hp = data.hp;
        PlayerData.ad = data.ad;
        PlayerData.ap = data.ap;
        PlayerData.addef = data.addef;
        PlayerData.apdef = data.apdef;

        PlayerData.strongArr = data.strongArr;
    }
    public void SetPlayerDataByBuy(RspBuy data)
    {
        PlayerData.diamond = data.dimond;
        PlayerData.coin = data.coin;
        PlayerData.power = data.power;
    }
    public void SetPlayerDataByPower(PushPower data)
    {
        PlayerData.power = data.power;
    }
    public void SetPlayerDataByTask(RspTakeTaskReward data)
    {
        PlayerData.coin = data.coin;
        PlayerData.lv = data.lv;
        PlayerData.exp = data.exp;
        PlayerData.taskArr = data.taskArr;
    }
    public void SetPlayerDataByTaskPsh(PushTaskPrgs data)
    {
        PlayerData.taskArr = data.taskArr;
    }
    public void SetPlayerDataByFBStart(RspFBFight data)
    {
        PlayerData.power = data.power;
    }
    public void SetPlayerDataByFBEnd(RspFBFightEnd data)
    {
        PlayerData.coin = data.coin;
        PlayerData.lv = data.lv;
        PlayerData.exp = data.exp;
        PlayerData.crystal = data.crystal;
        PlayerData.fuben = data.fuben;
    }
}
