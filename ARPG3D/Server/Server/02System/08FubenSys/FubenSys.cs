using PEProtocal;
using System;
using System.Collections.Generic;

namespace Server
{
    public class FubenSys
    {
        private static FubenSys instance = null;
        public static FubenSys Instance
        {
            get
            {
                if(instance == null)
                {
                    instance = new FubenSys();
                }
                return instance;
            }
        }
        private CfgSvc cfgSvc = null;
        private CacheSvc cacheSvc = null;
        public void Init()
        {
            cfgSvc = CfgSvc.Instance;
            cacheSvc = CacheSvc.Instance;
            PECommon.Log("FubenSys Init Done.");
        }

        public void ReqFBFight(MsgPack msgPack)
        {
            ReqFBFight data = msgPack.msg.reqFBFight;
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.RspFBFight
            };
            PlayerData playerData = cacheSvc.GetPlayerDataBySession(msgPack.session);
            MapCfg mapCfg = cfgSvc.GetMapCfg(data.FBid);
            int power = mapCfg.power;
            if(playerData.fuben < data.FBid)
            {
                gameMsg.err = (int)ErrorCode.ClientDataError;
            }
            else if (playerData.power < power)
            {
                gameMsg.err = (int)ErrorCode.LackPower;
            }
            else
            {
                playerData.power -= power;
                if (!cacheSvc.UpdatePlayerData(playerData.id, playerData))
                {
                    gameMsg.err = (int)ErrorCode.UpdateDBError;
                }
                else
                {
                    gameMsg.rspFBFight = new RspFBFight
                    {
                        FBid = data.FBid,
                        power = playerData.power,
                    };
                }
            }
            msgPack.session.SendMsg(gameMsg);
        }

        public void ReqFBFightEnd(MsgPack msgPack)
        {
            ReqFBFightEnd data = msgPack.msg.reqFBFightEnd;
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.RspFBFightEnd
            };

            if (data.win)
            {
                if (data.costtime > 0 && data.resthp > 0)
                {
                    MapCfg mapCfg = cfgSvc.GetMapCfg(data.fbid);
                    PlayerData playerData = cacheSvc.GetPlayerDataBySession(msgPack.session);
                    //任务进度数据更新
                    TaskSys.Instance.CalcTaskPrgs(playerData, 2);

                    playerData.coin += mapCfg.coin;
                    playerData.crystal += mapCfg.crystal;
                    PECommon.CalcExp(playerData, mapCfg.exp);

                    if (playerData.fuben == data.fbid)
                    {
                        playerData.fuben += 1;
                    }

                    if (!cacheSvc.UpdatePlayerData(playerData.id, playerData))
                    {
                        gameMsg.err = (int)ErrorCode.UpdateDBError;
                    }
                    else
                    {
                        RspFBFightEnd rspFBFight = new RspFBFightEnd
                        {
                            win = data.win,
                            fbid = data.fbid,
                            resthp = data.resthp,
                            costtime = data.costtime,

                            coin = playerData.coin,
                            lv = playerData.lv,
                            exp = playerData.exp,
                            crystal = playerData.crystal,
                            fuben = playerData.fuben
                        };

                        gameMsg.rspFBFightEnd = rspFBFight;
                    }
                }
            }
            else
            {
                gameMsg.err = (int)ErrorCode.ClientDataError;
            }

            msgPack.session.SendMsg(gameMsg);
        }
    }
}
