using PEProtocal;
using System;
using System.Collections.Generic;
using UnityEngine;

public class StateMgr : MonoBehaviour
{
    private Dictionary<AniState, IState> Dic_FSM = new Dictionary<AniState, IState>();
    public void Init()
    {
        Dic_FSM.Add(AniState.Idle, new StateIdle());
        Dic_FSM.Add(AniState.Move, new StateMove());
        Dic_FSM.Add(AniState.Attack, new StateAttack());
        Dic_FSM.Add(AniState.Born,new StateBorn());
        Dic_FSM.Add(AniState.Hit, new StateHit());
        Dic_FSM.Add(AniState.Die, new StateDie());

        PECommon.Log("Init StateMgr Done.");
    }
    
    public void ChangeStatus(EntityBase entity,AniState targetState, params object[] args)
    {
        if(entity.currentAniState == targetState)
        {
            return; 
        }

        if(Dic_FSM.ContainsKey(targetState))
        {
            if(entity.currentAniState != AniState.None)
            {
                Dic_FSM[entity.currentAniState].Exit(entity, args);
            }
            Dic_FSM[targetState].Enter(entity, args);
            Dic_FSM[targetState].Process(entity, args);
        }
    }
}