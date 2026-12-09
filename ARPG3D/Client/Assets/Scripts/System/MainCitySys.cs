using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class MainCitySys : SystemRoot
{
    private static MainCitySys instance = null;
    public static MainCitySys Instance => instance;

    public MainCityWnd mainCityWnd;
    public InfoWnd infoWnd;
    public GuideWnd guideWnd;
    public StrongWnd strongWnd;
    public ChatWnd chatWnd;
    public BuyWnd buyWnd;
    public TaskWnd taskWnd;
    public ShopWnd shopWnd;
    public MakeWnd makeWnd;

    private PlayerController playerController;
    private CharacterController characterController;
    private Transform Trans_characterCam;
    private AutoGuideCfg curAutoGuideCfg;
    private NavMeshAgent nav;
    private bool isNavGuide = false;
    private Transform[] Trans_NPCPos;

    // 仅在本次会话中有效的返回点，由常驻的 GameRoot 系统管理。
    private bool hasReturnPoint;
    private string returnSceneName;
    private Pose returnPose;

    public override void InitSys()
    {
        base.InitSys();
        instance = this;
        PECommon.Log("Init MainCity...");

        if(Trans_characterCam != null)
        {
            Trans_characterCam.gameObject.SetActive(false);
        }
    }

    //进入主场景
    public void EnterMainCity(bool restoreReturnPoint = false)
    {
        MapCfg mapCfg = resSvc.GetMapCfgData(Constants.MainCityMapID);
        bool useReturnPoint = restoreReturnPoint && hasReturnPoint
            && returnSceneName == mapCfg.sceneName;
        Pose spawnPose = useReturnPoint ? returnPose
            : new Pose(mapCfg.playerBornPos, Quaternion.Euler(mapCfg.playerBornRote));
        // 登录或创建角色会开始新的主城访问，不应沿用其他会话的位置和朝向。
        if (!restoreReturnPoint) hasReturnPoint = false;
        resSvc.AsyncLoadScene(mapCfg.sceneName, () =>
        {
            PECommon.Log("Enter MainCity...");

            //加载人物模型
            LoadPlayer(spawnPose);
            if (useReturnPoint) hasReturnPoint = false;

            mainCityWnd.SetWndState(true);

            GameRoot.Instance.GetComponent<AudioListener>().enabled = false;

            //播放主城背景音乐
            audioSvc.PlayBGMusic(Constants.BGMainCity);

            GameObject map = GameObject.FindGameObjectWithTag("MapRoot");
            MainCityMap mainCityMap = map.GetComponent<MainCityMap>();
            Trans_NPCPos = mainCityMap.Trans_NPC;

            if(Trans_characterCam != null)
            {
                Trans_characterCam.gameObject.SetActive(false);
            }
        });
    }

    //加载玩家模型
    private void LoadPlayer(Pose spawnPose)
    {
        GameObject player = resSvc.LoadPrefab(PathDefine.AssissnCityPlayerPrefab, true);
        player.transform.position = spawnPose.position;
        player.transform.rotation = spawnPose.rotation;
        player.transform.localScale = new Vector3(1.5F, 1.5F, 1.5F);

        isNavGuide = false;

        playerController = player.GetComponent<PlayerController>();
        playerController.Init();

        nav = player.GetComponent<NavMeshAgent>();
        characterController = player.GetComponent<CharacterController>();
        PlayerInputController.Instance.Bind(playerController, false);
    }

    public void SaveReturnPoint()
    {
        // 场景卸载后，其中的玩家引用会变为空。不要使用战斗中的玩家
        // 或其他场景的坐标覆盖已保存的主城返回点。
        if (playerController == null) return;
        string sceneName = resSvc.GetMapCfgData(Constants.MainCityMapID).sceneName;
        if (playerController.gameObject.scene.name != sceneName) return;

        StopNavTask();
        returnPose = new Pose(playerController.transform.position, playerController.transform.rotation);
        returnSceneName = sceneName;
        hasReturnPoint = true;
    }

    public bool TryJump()
    {
        if (playerController == null) return false;
        bool wasNavigating = isNavGuide;
        StopNavTask();
        if (wasNavigating)
        {
            Physics.SyncTransforms();
            characterController.Move(Vector3.down * 0.02f);
        }
        return playerController.TryJump();
    }

    public void SetMoveDir(Vector2 dir)
    {
        if (playerController == null) return;
        // 无方向输入时，不应取消任务的自动寻路。
        if (dir != Vector2.zero) StopNavTask();
        else if (isNavGuide) return;
        if (dir == Vector2.zero)
        {
            playerController.SetBlend(Constants.BlendIdle);
        }
        else
        {
            playerController.SetBlend(Constants.BlendWalk);
        }
        playerController.Dir = dir;
    }
    #region 角色信息面板中任务显示相关
    public void OpenInfoWnd()
    {
        StopNavTask();
        if(Trans_characterCam == null)
        {
            Trans_characterCam = GameObject.FindGameObjectWithTag("CharShowCam").transform;
        }
        Trans_characterCam.localPosition = playerController.transform.position + playerController.transform.forward * 3.8f + new Vector3(0, 1.2f, 0);
        Trans_characterCam.localEulerAngles = new Vector3(0, 180 + playerController.transform.localEulerAngles.y, 0);
        Trans_characterCam.localScale = Vector3.one;
        Trans_characterCam.gameObject.SetActive(true);
        infoWnd.SetWndState(true);
    }

    public void CloseInfoWnd()
    {
        if(Trans_characterCam != null)
        {
            Trans_characterCam.gameObject.SetActive(false);
            infoWnd.SetWndState(false);
        }
    }

    private float startRotate = 0;
    public void SetStartRotate()
    {
        startRotate = playerController.transform.localEulerAngles.y;
    }
    public void SetPlayerRotate(float rotate)
    {
        playerController.transform.localEulerAngles = new Vector3(0, startRotate + rotate, 0);
    }
    #endregion

    public void RunAutoGuide(AutoGuideCfg cfg)
    {
        if(cfg != null)
        {
            curAutoGuideCfg = cfg;
        }
        if(curAutoGuideCfg.npcID != -1)
        {
            float dis = Vector3.Distance(playerController.transform.position, Trans_NPCPos[cfg.npcID].position);
            if (dis < 0.5f)
            {
                isNavGuide = false;
                nav.isStopped = true;
                playerController.SetBlend(Constants.BlendIdle);
                characterController.enabled = true;
                nav.enabled = false;
                OpenGuideWnd();
            }
            else
            {
                isNavGuide = true;
                playerController.Dir = Vector2.zero;
                characterController.enabled = false;
                nav.enabled = true;
                nav.speed = Constants.PlayerMoveSpeed;
                nav.SetDestination(Trans_NPCPos[cfg.npcID].position);
                playerController.SetBlend(Constants.BlendWalk);
            }
        }
        else
        {
            OpenGuideWnd();
        }
    }

    private void Update()
    {
        if(isNavGuide)
        {
            IsArriveNavPos();
        }
    }
    private void IsArriveNavPos()
    {
        float dis = Vector3.Distance(playerController.transform.position, Trans_NPCPos[curAutoGuideCfg.npcID].position);
        if (dis < 0.5f)
        {
            isNavGuide = false;
            nav.isStopped = true;
            playerController.SetBlend(Constants.BlendIdle);
            characterController.enabled = true;
            nav.enabled = false;

            OpenGuideWnd();
        }
    }
    private void StopNavTask()
    {
        if (isNavGuide)
        {
            isNavGuide = false;

            nav.isStopped = true;
            nav.enabled = false;
            characterController.enabled = true;
            playerController.SetBlend(Constants.BlendIdle);
        }
    }

    public void OpenGuideWnd()
    {
        guideWnd.SetWndState(true);
    }
    public void OpenStrongWnd()
    {
        StopNavTask();
        strongWnd.SetWndState(true);
    }
    public void OpenChatWnd()
    {
        StopNavTask();
        chatWnd.SetWndState(true);
    }
    public void OpenShopWnd()
    {
        StopNavTask();
        shopWnd.SetWndState(true);
    }
    public void OpenMakeWnd()
    {
        StopNavTask();
        makeWnd.SetWndState(true);
    }
    public void OpenBuyWnd(int type)
    {
        StopNavTask();
        buyWnd.SetBuyType(type);
        buyWnd.SetWndState(true);
    }
    public void OpenTaskWnd()
    {
        StopNavTask();
        taskWnd.SetWndState(true);
    }
    public void EnterFuben()
    {
        StopNavTask();
        FubenSys.Instance.EnterFuben();
    }


    public AutoGuideCfg GetAutoGuideCfg()
    {
        return curAutoGuideCfg;
    }


    public void RspGuide(GameMsg gameMsg)
    {
        RspGuide data = gameMsg.rspGuide;

        GameRoot.AddTips(Constants.Color("任务奖励 金币+" + curAutoGuideCfg.coin + "  经验+" + curAutoGuideCfg.exp, TxtColor.Blue));

        switch (curAutoGuideCfg.actID)
        {
            case 0:
                //与智者对话
                break;
            case 1:
                EnterFuben();
                break;
            case 2:
                //进入强化界面
                OpenStrongWnd();
                break;
            case 3:
                //进入体力购买
                OpenBuyWnd(0);
                break;
            case 4:
                //进入金币铸造
                OpenBuyWnd(1);
                break;
            case 5:
                //进入世界聊天
                OpenChatWnd();
                break;
        }
        GameRoot.Instance.SetPlayerDataByGuide(data);
        mainCityWnd.RefreshUI();
    }
    public void RspStrong(GameMsg msg)
    {
        int zhanliPre = PECommon.GetFightByProps(GameRoot.Instance.PlayerData);
        GameRoot.Instance.SetPlayerDataByStrong(msg.rspStrong);
        int zhanliNow = PECommon.GetFightByProps(GameRoot.Instance.PlayerData);
        GameRoot.AddTips(Constants.Color("战力提升 " + (zhanliNow - zhanliPre), TxtColor.Blue));

        strongWnd.UpdateUI();
        mainCityWnd.RefreshUI();
    }

    public void RspChat(GameMsg gameMsg)
    {
        chatWnd.AddChatList(gameMsg.rspChat.name, gameMsg.rspChat.content);
    }
    public void RspBuy(GameMsg gameMsg)
    {
        RspBuy data = gameMsg.rspBuy;
        GameRoot.Instance.SetPlayerDataByBuy(data);
        GameRoot.AddTips("购买成功");

        mainCityWnd.RefreshUI();
        if (shopWnd.GetWndState())
        {
            shopWnd.RefreshUI();
        }
        if (makeWnd.GetWndState())
        {
            makeWnd.RefreshUI();
        }
        buyWnd.SetWndState(false);

        if (gameMsg.pushTaskPrgs != null)
        {
            GameRoot.Instance.SetPlayerDataByTaskPsh(gameMsg.pushTaskPrgs);
            if (taskWnd.GetWndState())
            {
                taskWnd.RefreshUI();
            }
        }
    }
    public void PushPower(GameMsg gameMsg)
    {
        PushPower data = gameMsg.pushPower;
        GameRoot.Instance.SetPlayerDataByPower(data);
        if (mainCityWnd.gameObject.activeSelf)
        {
            mainCityWnd.RefreshUI();
        }
    }
    public void RspTakeTaskReward(GameMsg msg)
    {
        RspTakeTaskReward data = msg.rspTakeTaskReward;
        GameRoot.Instance.SetPlayerDataByTask(data);

        taskWnd.RefreshUI();
        mainCityWnd.RefreshUI();
    }

    public void PshTaskPrgs(GameMsg msg)
    {
        PushTaskPrgs data = msg.pushTaskPrgs;
        GameRoot.Instance.SetPlayerDataByTaskPsh(data);

        if (taskWnd.GetWndState())
        {
            taskWnd.RefreshUI();
        }
    }
}

