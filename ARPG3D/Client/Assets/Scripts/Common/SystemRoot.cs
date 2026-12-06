using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SystemRoot : MonoBehaviour
{
    protected NetSvc netSvc;
    protected ResSvc resSvc;
    protected AudioSvc audioSvc;
    protected TimerSvc timerSvc;
    public virtual void InitSys()
    {
        netSvc = NetSvc.Instance;
        resSvc = ResSvc.Instance;
        audioSvc = AudioSvc.Instance;
        timerSvc = TimerSvc.Instance;
    }
}
