using PEProtocal;
using System;
using System.Collections.Generic;
public class StateMove : IState
{
    public void Enter(EntityBase entity, params object[] args)
    {
        PECommon.Log("Enter StateMove.");
        entity.currentAniState = AniState.Move;
    }

    public void Exit(EntityBase entity, params object[] args)
    {
        PECommon.Log("Exit StateMove.");
    }

    public void Process(EntityBase entity, params object[] args)
    {
        PECommon.Log("Process StateMove.");
        entity.SetBlend(Constants.BlendWalk);
    }
}
