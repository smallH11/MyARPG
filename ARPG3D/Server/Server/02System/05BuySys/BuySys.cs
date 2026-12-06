using PEProtocal;
using System;
using System.Collections.Generic;

namespace Server
{
    public class BuySys
    {
        private static BuySys instance = null;
        public static BuySys Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BuySys();
                }
                return instance;
            }
        }
        private CacheSvc cacheSvc = null;
        public void Init()
        {
            PECommon.Log("BuySys Init Done.");
            cacheSvc = CacheSvc.Instance;
        }

        public void ReqBuy(MsgPack msgPack)
        {
            ReqBuy reqBuy = msgPack.msg.reqBuy;
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.RspBuy
            };
            PlayerData playerData = cacheSvc.GetPlayerDataBySession(msgPack.session);
            if(playerData.diamond < reqBuy.cost)
            {
                gameMsg.err = (int)ErrorCode.LackDiamond;
            }
            else
            {
                playerData.diamond -= reqBuy.cost;
                PushTaskPrgs pushTaskPrgs = null;
                switch (reqBuy.type)
                {
                    case 1:
                        playerData.power += 100;
                        pushTaskPrgs = TaskSys.Instance.GetTaskPrgs(playerData, 4);
                        break;
                    case 2:
                        playerData.coin += 1000;
                        pushTaskPrgs = TaskSys.Instance.GetTaskPrgs(playerData, 5);
                        break;
                }
                if(!cacheSvc.UpdatePlayerData(playerData.id,playerData))
                {
                    gameMsg.err = (int)ErrorCode.UpdateDBError;
                }
                else
                {
                    RspBuy rspBuy = new RspBuy
                    {
                        type = reqBuy.type,
                        dimond = playerData.diamond,
                        coin = playerData.coin,
                        power = playerData.power,
                    };
                    gameMsg.rspBuy = rspBuy;
                    gameMsg.pushTaskPrgs = pushTaskPrgs;
                }
            }
            msgPack.session.SendMsg(gameMsg);
        }
    }
}
