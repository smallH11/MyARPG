using System;
using System.Collections.Generic;
using PEProtocal;
using UnityEngine;


public class StateAttack : IState
{
    public void Enter(EntityBase entity, params object[] args)
    {
        //PECommon.Log("Enter StateAttack.");
        entity.currentAniState = AniState.Attack;
        entity.curSkillCfg = ResSvc.Instance.GetSkillCfg((int)args[0]);
    }
    public void Exit(EntityBase entity, params object[] args)
    {
        //PECommon.Log("Exit StateAttack.");
        entity.ExitCurAttack();
    }
    public void Process(EntityBase entity, params object[] args)
    {
        //PECommon.Log("Process StateAttack.");

        if(entity.entityType == EntityType.Player)
        {
            entity.canRlsSkill = false;
        }

        entity.SkillAttack((int)args[0]);
    }
}
