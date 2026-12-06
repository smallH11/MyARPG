using PEProtocal;
using System;
using System.Collections.Generic;
using UnityEngine;


public class BattleMgr : MonoBehaviour
{
    private ResSvc resSvc = null;
    private AudioSvc audioSvc = null;

    private SkillMgr skillMgr;
    private StateMgr stateMgr;
    private MapMgr mapMgr;

    private MapCfg mapCfg;

    public EntityPlayer entitySelfPlayer;

    private Dictionary<string, EntityMonster> entityMonsterDic = new Dictionary<string, EntityMonster>();
    public void Init(int mapID,Action action)
    {
        resSvc = ResSvc.Instance;
        audioSvc = AudioSvc.Instance;

        skillMgr = gameObject.AddComponent<SkillMgr>();
        skillMgr.Init();
        stateMgr = gameObject.AddComponent<StateMgr>();
        stateMgr.Init();

        mapCfg = resSvc.GetMapCfgData(mapID);
        resSvc.AsyncLoadScene(mapCfg.sceneName, () =>
        {
            GameObject map = GameObject.FindGameObjectWithTag("MapRoot");
            mapMgr = map.GetComponent<MapMgr>();
            mapMgr.Init(this);

            //map.transform.localPosition = Vector3.zero;
            //map.transform.localScale = Vector3.one;

            Camera.main.transform.position = mapCfg.mainCamPos;
            Camera.main.transform.localEulerAngles = mapCfg.mainCamRote;

            LoadPlayer(mapCfg);
            entitySelfPlayer.Idle();

            //激活第一批次怪物
            ActiveCurrentBatchMonsters();

            audioSvc.PlayBGMusic(Constants.BGHuangYe);

            action?.Invoke();
        });
    }

    public bool triggerCheck = true;
    public bool isPauseGame = false;
    private void Update()
    {
        foreach (var item in entityMonsterDic)
        {
            EntityMonster entityMonster = item.Value;
            entityMonster.TickAILogic();
        }

        if (mapMgr != null)
        {
            if (triggerCheck && entityMonsterDic.Count == 0)
            {
                triggerCheck = false;
                bool isExist = mapMgr.SetNextTriggerOn();
                if (!isExist)
                {
                    EndBattle(true, entitySelfPlayer.HP);
                }
            }
        }
    }

    public void EndBattle(bool isWin, int restHp)
    {
        isPauseGame = true;
        audioSvc.StopBGMusic();
        BattleSys.Instance.EndBattle(isWin, restHp);
    }

    private void LoadPlayer(MapCfg mapCfg)
    {
        GameObject player = resSvc.LoadPrefab(PathDefine.AssissnBattlePlayerPrefab);
        player.transform.position = mapCfg.playerBornPos;
        player.transform.localEulerAngles = mapCfg.playerBornRote;
        player.transform.localScale = Vector3.one;

        entitySelfPlayer = new EntityPlayer
        {
            battleMgr = this,
            stateMgr = stateMgr,
            skillMgr = skillMgr
        };

        PlayerData playerData = GameRoot.Instance.PlayerData;
        entitySelfPlayer.Name = "AssassinBattle";
        entitySelfPlayer.SetBattleProps(new BattleProps
        {
            hp = playerData.hp,
            ad = playerData.ad,
            ap = playerData.ap,
            addef = playerData.addef,
            apdef = playerData.apdef,
            dodge = playerData.dodge,
            pierce = playerData.pierce,
            critical = playerData.critical
        });

        PlayerController playerController = player.GetComponent<PlayerController>();
        playerController.Init();

        entitySelfPlayer.SetCtrl(playerController);
    }

    public void SetSelfPlayerMoveDir(Vector2 dir)
    {
        if (entitySelfPlayer.canControl == false)
        {
            return;
        }
        //设置玩家移动
        //PECommon.Log(dir.ToString());
        if (entitySelfPlayer.currentAniState == AniState.Idle || entitySelfPlayer.currentAniState == AniState.Move)
        {
            if (dir == Vector2.zero)
            {
                entitySelfPlayer.Idle();
            }
            else
            {
                entitySelfPlayer.Move();
                entitySelfPlayer.SetDir(dir);
            }
        }
    }

    public void ReqReleaseSkill(int index)
    {
        switch (index)
        {
            case 0:
                ReleaseNormalAtk();
                break;
            case 1:
                ReleaseSkill1();
                break;
            case 2:
                ReleaseSkill2();
                break;
            case 3:
                ReleaseSkill3();
                break;
        }
    }

    private int[] normalAttack = new int[] { 111, 112, 113, 114, 115 };
    public int curNormalAttackIndex = 0;
    public double lastTime = 0;
    private void ReleaseNormalAtk()
    {
        PECommon.Log("Click Normal Atk");
        if (entitySelfPlayer.currentAniState == AniState.Attack)
        {
            double time = TimerSvc.Instance.GetNowTime();
            if (time - lastTime < Constants.ComboSpace && lastTime != 0)
            {
                if (normalAttack[curNormalAttackIndex] != normalAttack[normalAttack.Length - 1])
                {
                    curNormalAttackIndex++;
                    entitySelfPlayer.Que_Combo.Enqueue(normalAttack[curNormalAttackIndex]);
                    lastTime = time;
                }
                else
                {
                    curNormalAttackIndex = 0;
                    lastTime = 0;
                }
            }
        }
        else if (entitySelfPlayer.currentAniState == AniState.Idle || entitySelfPlayer.currentAniState == AniState.Move)
        {
            curNormalAttackIndex = 0;
            lastTime = TimerSvc.Instance.GetNowTime();
            entitySelfPlayer.Attack(normalAttack[curNormalAttackIndex]);
        }

    }

    private void ReleaseSkill1()
    {
        PECommon.Log("Click Skill1");
        entitySelfPlayer.Attack(101);
    }
    private void ReleaseSkill2()
    {
        PECommon.Log("Click Skill2");
        entitySelfPlayer.Attack(102);
    }
    private void ReleaseSkill3()
    {
        PECommon.Log("Click Skill3");
        entitySelfPlayer.Attack(103);
    }

    public Vector2 GetDirInput()
    {
        return BattleSys.Instance.GetDirInput();
    }


    public void LoadMonsterByWaveID(int wave)
    {
        for (int i = 0; i < mapCfg.monsterLst.Count; i++)
        {
            MonsterData monsterData = mapCfg.monsterLst[i];
            if (monsterData.mWave == wave)
            {
                GameObject monster = resSvc.LoadPrefab(monsterData.mCfg.resPath, true);
                monster.transform.localPosition = monsterData.mBornPos;
                monster.transform.localEulerAngles = monsterData.mBornRote;
                monster.transform.localScale = Vector3.one;
                monster.name = "m" + monsterData.mWave + "_" + monsterData.mIndex;

                EntityMonster entityMonster = new EntityMonster
                {
                    battleMgr = this,
                    stateMgr = stateMgr,
                    skillMgr = skillMgr
                };
                entityMonster.monsterData = monsterData;
                entityMonster.SetBattleProps(monsterData.mCfg.bps);
                entityMonster.Name = monster.name;

                MonsterController monsterController = monster.GetComponent<MonsterController>();
                monsterController.Init();
                entityMonster.SetCtrl(monsterController);

                monster.SetActive(false);
                entityMonsterDic.Add(monster.name, entityMonster);
                if (monsterData.mCfg.mType == MonsterType.Normal)
                {
                    GameRoot.Instance.dynamicWnd.AddHpItemInfo(monster.name, monsterController.Trans_HpRoot, entityMonster.HP);
                }
                else if(monsterData.mCfg.mType == MonsterType.Boss)
                {
                    BattleSys.Instance.playerCtrlWnd.SetBossHPBarState(true);
                }
            }
        }
    }
    public void ActiveCurrentBatchMonsters()
    {
        TimerSvc.Instance.AddTimeTask((int tid) =>
        {
            foreach (var item in entityMonsterDic)
            {
                item.Value.SetActive(true);
                item.Value.Born();
                TimerSvc.Instance.AddTimeTask((int id) =>
                {
                    //出生1秒钟后进入Idle
                    item.Value.Idle();
                }, 1000);
            }
        }, 500);
    }

    public List<EntityMonster> GetEntityMonsters()
    {
        List<EntityMonster> monsterLst = new List<EntityMonster>();
        foreach (var item in entityMonsterDic)
        {
            monsterLst.Add(item.Value);
        }
        return monsterLst;
    }

    public void RemoveMonster(string key)
    {
        EntityMonster entityMonster;
        if (entityMonsterDic.TryGetValue(key, out entityMonster))
        {
            entityMonsterDic.Remove(key);
            GameRoot.Instance.dynamicWnd.RemoveHpItemInfo(key);
        }
    }

    public bool CanRlsSkill()
    {
        return entitySelfPlayer.canRlsSkill;
    }
}