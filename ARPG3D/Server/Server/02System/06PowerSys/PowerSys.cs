using PEProtocal;
using System;
using System.Collections.Generic;

namespace Server
{
    public class PowerSys
    {
        private static PowerSys instance = null;
        public static PowerSys Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PowerSys();
                }
                return instance;
            }
        }
        private CacheSvc cacheSvc = null;
        private TimerSvc timerSvc = null;

        public void Init()
        {
            cacheSvc = CacheSvc.Instance;
            timerSvc = TimerSvc.Instance;

            TimerSvc.Instance.AddTimeTask(CalcPowerAdd, PECommon.PowerAddSpace, PETimeUnit.Minute, 0);
            PECommon.Log("PowerSys Init Done.");
        }
        private void CalcPowerAdd(int tid)
        {
            PECommon.Log("All Online Player Calc Power Incress....");
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.PushPower
            };
            gameMsg.pushPower = new PushPower();
            Dictionary<ServerSession, PlayerData> onlineDic = cacheSvc.GetOnlineDic();
            foreach(var item in onlineDic)
            {
                PlayerData playerData = item.Value;
                ServerSession serverSession = item.Key;

                int powerMax = PECommon.GetPowerLimit(playerData.lv);
                if(playerData.power >= powerMax)
                {
                    continue;
                }
                else
                {
                    playerData.power += PECommon.PowerAddCount;
                    playerData.time = timerSvc.GetNowTime();
                    if(playerData.power > powerMax)
                    {
                        playerData.power = powerMax;
                    }
                }
                if(!cacheSvc.UpdatePlayerData(playerData.id,playerData))
                {
                    gameMsg.err = (int)ErrorCode.UpdateDBError;
                }
                else
                {
                    gameMsg.pushPower.power = playerData.power;
                    serverSession.SendMsg(gameMsg);
                }
            }
        }
    }
}
