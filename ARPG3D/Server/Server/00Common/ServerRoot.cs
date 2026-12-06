using System;
using System.Collections.Generic;
using System.Text;

namespace Server
{
    class ServerRoot
    {
        private static ServerRoot instance = null;
        public static ServerRoot Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ServerRoot();
                }
                return instance;
            }
        }

        public void Init()
        {
            //初始化数据库
            DBMgr.Instance.Init();
            //初始化数据缓存服务
            CacheSvc.Instance.Init();
            //初始化网络服务
            NetSvc.Instance.Init();
            CfgSvc.Instance.Init();
            TimerSvc.Instance.Init();

            //初始化登录业务系统
            LoginSys.Instance.Init();
            GuideSys.Instance.Init();
            StrongSys.Instance.Init();
            ChatSys.Instance.Init();
            BuySys.Instance.Init();
            PowerSys.Instance.Init();
            TaskSys.Instance.Init();
            FubenSys.Instance.Init();
        }

        public void Update()
        {
            NetSvc.Instance.Update();
            TimerSvc.Instance.Update();
        }

        private int sessionID = 0;
        public int GetSessionID()
        {
            if(sessionID > int.MaxValue)
            {
                sessionID = 0;
            }
            return sessionID += 1;
        }

}
}
