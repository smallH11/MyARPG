using System;
using System.Collections.Generic;
public interface IState
{
    void Enter(EntityBase entity, params object[] args);

    void Process(EntityBase entity, params object[] args);

    void Exit(EntityBase entity, params object[] args);
}

public enum AniState
{
    None,
    Idle,
    Move,
    Attack,
    Born,
    Hit,
    Die,
}