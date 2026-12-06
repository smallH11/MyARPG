using System;
using System.Collections.Generic;
using UnityEngine;


public class EntityPlayer : EntityBase
{
    public EntityPlayer()
    {
        entityType = EntityType.Player;
    }
    public override Vector2 GetDirInput()
    {
        return battleMgr.GetDirInput();
    }

    public override Vector2 CalcTargetDir()
    {
        EntityMonster closedMonster = FindClosedTarget();
        if (closedMonster != null)
        {
            Vector3 monsPos = closedMonster.GetPos();
            Vector3 selfPos = GetPos();
            Vector2 dir = new Vector2(monsPos.x - selfPos.x, monsPos.z - selfPos.z);
            return dir.normalized;
        }
        else
        {
            return Vector2.zero;
        }
    }
    private EntityMonster FindClosedTarget()
    {
        List<EntityMonster> List_Monster = battleMgr.GetEntityMonsters();
        if (List_Monster == null || List_Monster.Count == 0)
        {
            return null;
        }
        EntityMonster ClosedMonster = null;
        float minDis = 0;
        Vector3 selfPos = GetPos();
        for (int i = 0; i < List_Monster.Count; i++)
        {
            if (i == 0)
            {
                Vector3 MonsPos = List_Monster[i].GetPos();
                minDis = Vector3.Distance(selfPos, MonsPos);
                ClosedMonster = List_Monster[0];
            }
            else
            {
                Vector3 MonsPos = List_Monster[i].GetPos();
                float dis = Vector3.Distance(selfPos, MonsPos);
                if (dis < minDis)
                {
                    minDis = dis;
                    ClosedMonster = List_Monster[i];
                }
            }
        }
        return ClosedMonster;
    }

    public override void SetHpPrg(int oldval, int newval)
    {
        BattleSys.Instance.playerCtrlWnd.SetSelfHPBarVal(newval);
    }

    public override void SetDodge()
    {
        GameRoot.Instance.dynamicWnd.SetSelfDodge();
    }
}
