using PEProtocal;
using System;
using UnityEngine;

public class TimerSvc : SystemRoot
{
    private static TimerSvc instance = null;
    public static TimerSvc Instance => instance;

    private PETimer pt;
    public void InitSvc()
    {
        instance = this;

        pt = new PETimer();

        pt.SetLog((string info) =>
        {
            PECommon.Log(info);
        });

        PECommon.Log("Init TimerSvc...");
    }

    private void Update()
    {
        pt?.Update();
    }

    public int AddTimeTask(Action<int> callback,double delay,PETimeUnit timeUnit = PETimeUnit.Millisecond,int count = 1)
    {
        return pt.AddTimeTask(callback, delay, timeUnit, count);
    }

    public double GetNowTime()
    {
        return pt.GetMillisecondsTime();
    }
    public void DelTask(int tid)
    {
        pt.DeleteTimeTask(tid);
    }
}
