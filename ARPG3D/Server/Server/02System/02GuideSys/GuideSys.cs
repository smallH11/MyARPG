using PEProtocal;
using System;

namespace Server
{
    public class GuideSys
    {
        private static GuideSys instance = null;
        public static GuideSys Instance
        {
            get
            {
                if(instance == null)
                {
                    instance = new GuideSys();
                }
                return instance;
            }
        }
        private CacheSvc cacheSvc = null;
        private CfgSvc cfgSvc = null;
        public void Init()
        {
            instance = this;
            cacheSvc = CacheSvc.Instance;
            cfgSvc = CfgSvc.Instance;
            PECommon.Log("GuideSys Init Done.");
        }

        public void ReqGuide(MsgPack msgPack)
        {
            ReqGuide data = msgPack.msg.reqGuide;
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.RspGuide
            };

            PlayerData playerData = cacheSvc.GetPlayerDataBySession(msgPack.session);
            GuideCfg guideCfg = cfgSvc.GetGuideData(data.guideid);

            if(data.guideid == playerData.guideid)
            {
                //检测是否为智者点拔任务
                if (playerData.guideid == 1001)
                {
                    TaskSys.Instance.CalcTaskPrgs(playerData, 1);
                }

                playerData.guideid += 1;
                playerData.coin += guideCfg.coin;
                CalcExp(playerData, guideCfg.exp);

                if (!cacheSvc.UpdatePlayerData(playerData.id, playerData))
                {
                    gameMsg.err = (int)ErrorCode.UpdateDBError;
                }
                else
                {
                    gameMsg.rspGuide = new RspGuide
                    {
                        guideid = playerData.guideid,
                        coin = playerData.coin,
                        lv = playerData.lv,
                        exp = playerData.exp
                    };
                }
            }
            else
            {
                gameMsg.err = (int)ErrorCode.ServerDataError;
            }
            msgPack.session.SendMsg(gameMsg);
        }
        private void CalcExp(PlayerData pd, int addExp)
        {
            int curtLv = pd.lv;
            int curtExp = pd.exp;
            int addRestExp = addExp;
            while (true)
            {
                int upNeedExp = PECommon.GetExpUpValByLv(curtLv) - curtExp;
                if (addRestExp >= upNeedExp)
                {
                    curtLv += 1;
                    curtExp = 0;
                    addRestExp -= upNeedExp;
                }
                else
                {
                    pd.lv = curtLv;
                    pd.exp = curtExp + addRestExp;
                    break;
                }
            }
        }
    }
}
