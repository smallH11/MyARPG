using PEProtocal;
using System.Collections.Generic;

namespace Server
{
    class CacheSvc
    {
        private static CacheSvc instance = null;
        public static CacheSvc Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new CacheSvc();
                }
                return instance;
            }
        }

        private DBMgr dBMgr;
        private Dictionary<string, ServerSession> onLineAcctDic = new Dictionary<string, ServerSession>();
        private Dictionary<ServerSession, PlayerData> onLineSessionDic = new Dictionary<ServerSession, PlayerData>();
        public void Init()
        {
            dBMgr = DBMgr.Instance;
            PECommon.Log("CacheSvc Init Done.");
        }

        //账号是否在线
        public bool IsAcctOnLine(string account)
        {
            return onLineAcctDic.ContainsKey(account);
        }

        //获取PlayerData数据
        public PlayerData GetPlayerData(string account, string password)
        {
            //从数据库中获取PlayerData
            return dBMgr.QueryPlayerData(account, password);
        }

        //登录游戏，将数据存入缓存队列中
        public void AcctOnline(string account, ServerSession session, PlayerData playerData)
        {
            onLineAcctDic.Add(account, session);
            onLineSessionDic.Add(session, playerData);
        }

        //判断数据库中是否存在该名字
        public bool IsNameExist(string name)
        {
            return dBMgr.QueryNameData(name);
        }

        //从缓存中获取玩家数据
        public PlayerData GetPlayerDataBySession(ServerSession session)
        {
            if (onLineSessionDic.TryGetValue(session,out PlayerData playerData))
            {
                return playerData;
            }
            else
            {
                return null;
            }
        }
        public Dictionary<ServerSession, PlayerData> GetOnlineDic()
        {
            return onLineSessionDic;
        }
        public ServerSession GetOnlineServersession(int ID)
        {
            ServerSession session = null;
            foreach (var item in onLineSessionDic)
            {
                if (item.Value.id == ID)
                {
                    session = item.Key;
                    break;
                }
            }
            return session;
        }


        public List<ServerSession> GetOnlineServerSessions()
        {
            List<ServerSession> lst = new List<ServerSession>();
            foreach (var item in onLineSessionDic)
            {
                lst.Add(item.Key);
            }
            return lst;
        }

        //更新数据库中玩家数据
        public bool UpdatePlayerData(int id, PlayerData playerData)
        {
            return dBMgr.UpdatePlayerData(id, playerData);
        }


        //清除缓存
        public void AcctOffLine(ServerSession session)
        {
            foreach(var item in onLineAcctDic)
            {
                if(item.Value == session)
                {
                    onLineAcctDic.Remove(item.Key);
                    break;
                }
            }
            bool succ = onLineSessionDic.Remove(session);
            PECommon.Log("Offline Result: SessionID:" + session.sessionID + "  " + succ);
        }
    }
}
