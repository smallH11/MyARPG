using PEProtocal;
using System;
using System.Collections.Generic;
using UnityEngine;
public class StateIdle : IState
{
    public void Enter(EntityBase entity, params object[] args)
    {
        PECommon.Log("Enter StateIdle.");

        entity.currentAniState = AniState.Idle;
        entity.SetDir(Vector2.zero);
        entity.skEndCB = -1;
    }

    public void Exit(EntityBase entity, params object[] args)
    {
        PECommon.Log("Exit StateIdle.");
    }

    public void Process(EntityBase entity, params object[] args)
    {
        PECommon.Log("Process StateIdle.");

        if (entity.nextSkillID != 0)
        {
            entity.Attack(entity.nextSkillID);
        }
        else
        {
            if(entity.entityType == EntityType.Player)
            {
                entity.canRlsSkill = true;
            }

            if (entity.GetDirInput() != Vector2.zero)
            {
                entity.Move();
                entity.SetDir(entity.GetDirInput());
            }
            else
            {
                entity.SetBlend(Constants.BlendIdle);
            }
        }
    }
}