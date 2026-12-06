using PEProtocal;
using System;
using System.Collections.Generic;
using UnityEngine;

public class MapMgr : MonoBehaviour
{
    //public TriggerData[] triggerDatas;
    private int waveIndex = 1;//默认生成第一波怪物
    private BattleMgr battleMgr;

    public void Init(BattleMgr battle)
    {
        battleMgr = battle;

        //实例化第一批怪物
        battleMgr.LoadMonsterByWaveID(waveIndex);

        PECommon.Log("Init MapMgr Done.");
    }

    public void TriggerMonsterBorn(int wave)
    {
        if (battleMgr != null)
        {
            /*
            BoxCollider boxCollider = triggerData.gameObject.GetComponent<BoxCollider>();
            boxCollider.isTrigger = false;
            */

            battleMgr.LoadMonsterByWaveID(wave);
            battleMgr.ActiveCurrentBatchMonsters();
            battleMgr.triggerCheck = true;
        }
    }
    public bool SetNextTriggerOn()
    {
        waveIndex += 1;
        Debug.Log(waveIndex);
        /*
        for (int i = 0; i < triggerDatas.Length; i++)
        {
            if (triggerDatas[i].triggerWave == waveIndex)
            {
                BoxCollider boxCollider = triggerDatas[i].GetComponent<BoxCollider>();
                boxCollider.isTrigger = true;
                return true;
            }
        }
        return false;
        */
        if(waveIndex > 3)
        {
            return false;
        }
        else
        {
            TriggerMonsterBorn(waveIndex);
            return true;
        }
    }
}