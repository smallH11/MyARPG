using PEProtocal;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SkillMgr : MonoBehaviour
{
    private ResSvc resSvc = null;
    private TimerSvc timerSvc = null;
    public void Init()
    {
        PECommon.Log("Init SkillMgr Done.");

        resSvc = ResSvc.Instance;
        timerSvc = TimerSvc.Instance;
    }

    public void SkillAttack(EntityBase entity, int skillID)
    {
        entity.skMoveCBLst.Clear();
        entity.skActionCBLst.Clear();

        AttackDamage(entity, skillID);
        AttackEffect(entity, skillID);
    }

    private void AttackDamage(EntityBase entity, int skillID)
    {
        SkillCfg skillCfg = resSvc.GetSkillCfg(skillID);
        List<int> skillActionList = skillCfg.skillActionLst;
        int sum = 0;
        for (int i = 0; i < skillActionList.Count; i++)
        {
            SkillActionCfg skillActionCfg = resSvc.GetSkillActionCfg(skillActionList[i]);
            sum += skillActionCfg.delayTime;
            int index = i;
            if (sum > 0)
            {
                int actId = timerSvc.AddTimeTask((int tid) =>
                {
                    SkillAction(entity, skillCfg, index);
                    entity.RmvActionCB(tid);
                }, sum);
                entity.skActionCBLst.Add(actId);
            }
            else
            {
                SkillAction(entity, skillCfg, index);
            }
        }
    }
    private void SkillAction(EntityBase caster, SkillCfg skillCfg, int index)
    {
        SkillActionCfg skillActionCfg = resSvc.GetSkillActionCfg(skillCfg.skillActionLst[index]);
        int damage = skillCfg.skillDamageLst[index];

        if (caster.entityType == EntityType.Player)
        {
            List<EntityMonster> entityMonsters = caster.battleMgr.GetEntityMonsters();
            for (int i = 0; i < entityMonsters.Count; i++)
            {
                EntityMonster target = entityMonsters[i];
                if (InRange(caster.GetPos(), target.GetPos(), skillActionCfg.radius) && InAngle(caster.GetTrans(), target.GetPos(), skillActionCfg.angle))
                {
                    CalcDamage(caster, target, skillCfg, damage);
                }
            }
        }
        else if (caster.entityType == EntityType.Monster)
        {
            EntityPlayer target = caster.battleMgr.entitySelfPlayer;
            if (InRange(caster.GetPos(), target.GetPos(), skillActionCfg.radius) && InAngle(caster.GetTrans(), target.GetPos(), skillActionCfg.angle))
            {
                CalcDamage(caster, target, skillCfg, damage);
            }
        }
    }

    System.Random rd = new System.Random();
    private void CalcDamage(EntityBase caster, EntityBase target, SkillCfg skillCfg, int damage)
    {
        int dmgSum = damage;
        if (skillCfg.dmgType == DamageType.AD)
        {
            //计算闪避
            int dodgeNum = PETools.randomInt(1, 100, rd);
            if (dodgeNum <= target.Props.dodge)
            {
                //UI显示闪避 TODO
                //PECommon.Log("闪避Rate:" + dodgeNum + "/" + target.Props.dodge);
                target.SetDodge();
                return;
            }
            //计算属性加成
            dmgSum += caster.Props.ad;

            //计算暴击
            int criticalNum = PETools.randomInt(1, 100, rd);
            if (criticalNum <= caster.Props.critical)
            {
                float criticalRate = 1 + (PETools.randomInt(1, 100, rd) / 100.0f);
                dmgSum = (int)criticalRate * dmgSum;
                target.SetCritical(dmgSum);
                //PECommon.Log("暴击Rate:" + criticalNum + "/" + caster.Props.critical);
            }

            //计算穿甲
            int addef = (int)((1 - caster.Props.pierce / 100.0f) * target.Props.addef);
            dmgSum -= addef;
        }
        else if (skillCfg.dmgType == DamageType.AP)
        {
            //计算属性加成
            dmgSum += caster.Props.ap;
            //计算魔法抗性
            dmgSum -= target.Props.apdef;
        }
        else { }

        //最终伤害
        if (dmgSum < 0)
        {
            dmgSum = 0;
            return;
        }
        target.SetHurt(dmgSum);

        if (target.HP < dmgSum)
        {
            target.HP = 0;
            //目标死亡
            target.Die();
            if(target.entityType == EntityType.Monster)
            {
                target.battleMgr.RemoveMonster(target.Name);
            }
            else if(target.entityType == EntityType.Player)
            {
                target.battleMgr.EndBattle(false, 0);
                target.battleMgr.entitySelfPlayer = null;
            }
        }
        else
        {
            target.HP -= dmgSum;
            if (target.entityState == EntityState.None && target.GetBreakState())
            {
                target.Hit();
            }
        }
    }
    private bool InRange(Vector3 from, Vector3 to, float range)
    {
        float dis = Vector3.Distance(from, to);
        if (dis <= range)
        {
            return true;
        }
        return false;
    }
    private bool InAngle(Transform trans, Vector3 to, float angle)
    {
        if (angle == 360)
        {
            return true;
        }

        Vector3 start = trans.forward;
        Vector3 dir = (to - trans.position).normalized;
        float ang = Vector3.Angle(start, dir);
        if (ang <= angle / 2)
        {
            return true;
        }
        return false;

    }

    private void AttackEffect(EntityBase entity, int skillID)
    {
        SkillCfg skillCfg = resSvc.GetSkillCfg(skillID);

        if (!skillCfg.isCollide)
        {
            Physics.IgnoreLayerCollision(9, 10);
            timerSvc.AddTimeTask((int tid) =>
            {
                Physics.IgnoreLayerCollision(9, 10, false);
            }, skillCfg.skillTime);
        }

        if (entity.entityType == EntityType.Player)
        {
            if (entity.GetDirInput() == Vector2.zero)
            {
                Vector2 dir = entity.CalcTargetDir();
                if (dir != Vector2.zero)
                {
                    entity.SetAtkRotation(dir);
                }
            }
            else
            {
                entity.SetAtkRotation(entity.GetDirInput(), true);
            }
        }

        entity.SetAction(skillCfg.aniAction);
        entity.SetFX(skillCfg.fx, skillCfg.skillTime);
        CalcSkillMove(entity, skillCfg);

        entity.canControl = false;
        entity.SetDir(Vector2.zero);

        if (!skillCfg.isBreak)
        {
            entity.entityState = EntityState.BatiState;
        }

        entity.skEndCB = timerSvc.AddTimeTask((int tid) =>
        {
            entity.Idle();
        }, skillCfg.skillTime);
    }

    private void CalcSkillMove(EntityBase entity, SkillCfg skillCfg)
    {
        List<int> skillMoveList = skillCfg.skillMoveLst;
        int sum = 0;
        for (int i = 0; i < skillMoveList.Count; i++)
        {
            SkillMoveCfg skillMoveCfg = resSvc.GetSkillMoveCfg(skillMoveList[i]);
            float speed = skillMoveCfg.moveDis / (skillMoveCfg.moveTime / 1000f);
            sum += skillMoveCfg.delayTime;
            if (sum > 0)
            {
                int moveId = timerSvc.AddTimeTask((int tid) =>
                {
                    entity.SetSkillMoveState(true, speed);
                    entity.RmvMoveCB(tid);
                }, sum);
                entity.skMoveCBLst.Add(moveId);
            }
            else
            {
                entity.SetSkillMoveState(true, speed);
            }
            sum += skillMoveCfg.moveTime;
            int stopId = timerSvc.AddTimeTask((int tid) =>
            {
                entity.SetSkillMoveState(false);
                entity.RmvMoveCB(tid);
            }, sum);
            entity.skMoveCBLst.Add(stopId);
        }
    }
}