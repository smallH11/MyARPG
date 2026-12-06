using PEProtocal;
using System;
using System.Collections.Generic;

namespace Server
{
    public class ChatSys
    {
        private static ChatSys instance = null;
        public static ChatSys Instance
        {
            get
            {
                if(instance == null)
                {
                    instance = new ChatSys();
                }
                return instance;
            }
        }
        private CacheSvc cacheSvc = null;
        public void Init()
        {
            PECommon.Log("ChatSys Init Done.");
            cacheSvc = CacheSvc.Instance;
        }

        public void ReqChat(MsgPack msgPack)
        {
            ReqChat reqChat = msgPack.msg.reqChat;
            PlayerData playerData = cacheSvc.GetPlayerDataBySession(msgPack.session);

            //任务进度数据更新
            TaskSys.Instance.CalcTaskPrgs(playerData, 6);

            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.RspChat,
                rspChat = new RspChat
                {
                    name = playerData.name,
                    content = reqChat.content
                }
            };
            List<ServerSession> onlineSession = cacheSvc.GetOnlineServerSessions();
            byte[] bytes = PENet.PETool.PackNetMsg(gameMsg);
            for(int i = 0; i < onlineSession.Count; i++)
            {
                onlineSession[i].SendMsg(gameMsg);
            }
        }
    }
}
