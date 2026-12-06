using System;
using System.Collections.Generic;
using UnityEngine;


public class EntityMonster : EntityBase
{
    public EntityMonster()
    {
        entityType = EntityType.Monster;
    }
    public MonsterData monsterData;

    private float checkTime = 2;
    private float checkCountTime = 0;

    private float atkTime = 2;
    private float atkCountTime = 0;

    private float chaseDis = 10;
    private float curDis;

    public override void SetBattleProps(BattleProps props)
    {
        int level = monsterData.mLevel;

        BattleProps p = new BattleProps
        {
            hp = props.hp * level,
            ad = props.ad * level,
            ap = props.ap * level,
            addef = props.addef * level,
            apdef = props.apdef * level,
            dodge = props.dodge * level,
            pierce = props.pierce * level,
            critical = props.critical * level
        };

        Props = p;
        HP = p.hp;
    }


    bool runAI = true;
    public override void TickAILogic()
    {
        if (!runAI)
        {
            return;
        }

        if (currentAniState == AniState.Idle || currentAniState == AniState.Move)
        {
            if(battleMgr.isPauseGame)
            {
                Idle();
                return;
            }
            curDis = Vector3.Distance(GetPos(), battleMgr.entitySelfPlayer.GetPos());
            if(curDis > chaseDis)
            {
                Idle();
                return;
            }

            float delta = Time.deltaTime;
            checkCountTime += delta;
            if (checkCountTime < checkTime)
            {
                return;
            }
            else
            {
                Vector2 dir = CalcTargetDir();
                if (!InAtkRange())
                {
                    SetDir(dir);
                    Move();
                }
                else
                {
                    SetDir(Vector2.zero);
                    atkCountTime += checkCountTime;
                    if (atkCountTime > atkTime)
                    {
                        SetAtkRotation(dir, false);
                        Attack(monsterData.mCfg.skillID);
                        atkCountTime = 0;
                    }
                    else
                    {
                        Idle();
                    }
                }
                checkCountTime = 0;
                checkTime = PETools.randomInt(1, 5) * 1.0f / 10;
            }
        }
    }
    public override Vector2 CalcTargetDir()
    {
        EntityPlayer entityPlayer = battleMgr.entitySelfPlayer;
        if (entityPlayer == null || entityPlayer.currentAniState == AniState.Die)
        {
            runAI = false;
            return Vector2.zero;
        }
        else
        {
            Vector3 target = entityPlayer.GetPos();
            Vector3 self = GetPos();
            return new Vector2(target.x - self.x, target.z - self.z).normalized;
        }
    }

    private bool InAtkRange()
    {
        EntityPlayer entityPlayer = battleMgr.entitySelfPlayer;
        if (entityPlayer == null || entityPlayer.currentAniState == AniState.Die)
        {
            runAI = false;
            return false;
        }
        else
        {
            Vector3 playerPos = entityPlayer.GetPos();
            Vector3 selfPos = GetPos();
            playerPos.y = 0;
            selfPos.y = 0;
            float dis = Vector3.Distance(playerPos, selfPos);
            if (dis <= monsterData.mCfg.atkDis)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public override bool GetBreakState()
    {
        if (monsterData.mCfg.isStop)
        {
            if (curSkillCfg != null)
            {
                return curSkillCfg.isBreak;
            }
            else
            {
                return true;
            }
        }
        else
        {
            return false;
        }
    }
    public override void SetHpPrg(int oldval, int newval)
    {
        if(monsterData.mCfg.mType == MonsterType.Boss)
        {
            BattleSys.Instance.playerCtrlWnd.SetBossHPBarVal(oldval, newval,Props.hp);
        }
        else
        {
            base.SetHpPrg(oldval, newval);
        }
    }
}
