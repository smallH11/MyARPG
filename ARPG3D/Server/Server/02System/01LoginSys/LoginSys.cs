using PEProtocal;

namespace Server
{
    class LoginSys
    {
        private static LoginSys instance;
        public static LoginSys Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new LoginSys();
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
            PECommon.Log("LoginSys Init Done.");
        }

        //处理ReqLogin消息 并且 回复消息
        public void ReqLogin(MsgPack msgPack)
        {
            ReqLogin data = msgPack.msg.reqLogin;
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.RspLogin
            };
            //判断该账号的用户是否在线
            if (cacheSvc.IsAcctOnLine(data.account))
            {
                //如果在线 则提示已在线
                gameMsg.err = (int)ErrorCode.AcctIsOnline;
            }
            else
            {
                //如果不在线 则获取该用户的数据
                PlayerData pd = cacheSvc.GetPlayerData(data.account, data.password);
                if (pd == null)
                {
                    gameMsg.err = (int)ErrorCode.WrongPass;
                }
                else
                {
                    //计算离线体力增长
                    int power = pd.power;
                    long now = timerSvc.GetNowTime();
                    long milliseconds = now - pd.time;
                    int addPower = (int)(milliseconds / (1000 * 60 * PECommon.PowerAddSpace)) * PECommon.PowerAddCount;
                    if (addPower > 0)
                    {
                        int powerMax = PECommon.GetPowerLimit(pd.lv);
                        if (pd.power < powerMax)
                        {
                            pd.power += addPower;
                            if (pd.power > powerMax)
                            {
                                pd.power = powerMax;
                            }
                        }
                    }

                    if (power != pd.power)
                    {
                        cacheSvc.UpdatePlayerData(pd.id, pd);
                    }
                    gameMsg.rspLogin = new RspLogin
                    { playerData = pd };
                    cacheSvc.AcctOnline(data.account, msgPack.session, pd);
                }
            }
            msgPack.session.SendMsg(gameMsg);
        }

        //处理ReqName消息 并且 回复消息
        public void ReqName(MsgPack msgPack)
        {
            ReqName data = msgPack.msg.reqName;
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.RspName
            };
            //判断该用户设置的名字是否已经存在
            if(cacheSvc.IsNameExist(data.name))
            {
                //如果存在 则提示名字已存在
                gameMsg.err = (int)ErrorCode.NameIsExist;
            }
            else
            {
                //如果不存在 则向数据库中插入用户设置的名字
                PlayerData playerData = cacheSvc.GetPlayerDataBySession(msgPack.session);
                playerData.name = data.name;
                if (!cacheSvc.UpdatePlayerData(playerData.id, playerData))
                {
                    gameMsg.err = (int)ErrorCode.UpdateDBError;
                }
                else
                {
                    gameMsg.rspName = new RspName { name = data.name };
                }
            }
            msgPack.session.SendMsg(gameMsg);
        }

        public void ClearOfflineData(ServerSession session)
        {
            //写入下线时间
            PlayerData pd = cacheSvc.GetPlayerDataBySession(session);
            if (pd != null)
            {
                pd.time = timerSvc.GetNowTime();
                if (!cacheSvc.UpdatePlayerData(pd.id, pd))
                {
                    PECommon.Log("Update offline time error", LogType.Error);
                }
                cacheSvc.AcctOffLine(session);
            }
        }
    }
}
