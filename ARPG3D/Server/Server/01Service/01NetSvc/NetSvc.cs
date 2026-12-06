using PENet;
using PEProtocal;
using System.Collections.Generic;

namespace Server
{
    //消息包——封装了ServerSession和GameMsg，用于向消息对应的客户端回复消息
    public class MsgPack
    {
        public ServerSession session;
        public GameMsg msg;
        public MsgPack(ServerSession session, GameMsg msg)
        {
            this.session = session;
            this.msg = msg;
        }
    }

    public class NetSvc
    {
        private static NetSvc instance = null;
        public static NetSvc Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new NetSvc();
                }
                return instance;
            }
        }

        //消息包的队列
        public Queue<MsgPack> msgPackQue = new Queue<MsgPack>();
        public static readonly string obj = "lock"; //对消息包队列的锁
        public void Init()
        {
            PESocket<ServerSession, GameMsg> server = new PESocket<ServerSession, GameMsg>();
            server.StartAsServer(SrvCfg.srvIP, SrvCfg.srvPort);

            PECommon.Log("NetSvc Init Done.");
        }

        //将新消息加入消息包队列中
        public void AddMsgQue(ServerSession session, GameMsg gameMsg)
        {
            lock (obj)
            {
                msgPackQue.Enqueue(new MsgPack(session, gameMsg));
            }
        }
        public void Update()
        {
            //取出消息包队列中的消息包
            if (msgPackQue.Count > 0)
            {
                PECommon.Log("QueCount:" + msgPackQue.Count);
                lock (obj)
                {
                    MsgPack msgPack = msgPackQue.Dequeue();
                    HandleOutMsg(msgPack);
                }
            }
        }

        //消息分发
        private void HandleOutMsg(MsgPack msgPack)
        {
            switch ((CMD)msgPack.msg.cmd)
            {
                case CMD.ReqLogin:
                    LoginSys.Instance.ReqLogin(msgPack);
                    break;
                case CMD.ReqName:
                    LoginSys.Instance.ReqName(msgPack);
                    break;
                case CMD.ReqGuide:
                    GuideSys.Instance.ReqGuide(msgPack);
                    break;
                case CMD.ReqStrong:
                    StrongSys.Instance.ReqStrong(msgPack);
                        break;
                case CMD.ReqChat:
                    ChatSys.Instance.ReqChat(msgPack);
                    break;
                case CMD.ReqBuy:
                    BuySys.Instance.ReqBuy(msgPack);
                    break;
                case CMD.ReqTakeTaskReward:
                    TaskSys.Instance.ReqTakeTaskReward(msgPack);
                    break;
                case CMD.ReqFBFight:
                    FubenSys.Instance.ReqFBFight(msgPack);
                    break;
                case CMD.ReqFBFightEnd:
                    FubenSys.Instance.ReqFBFightEnd(msgPack);
                    break;
            }

        }
    }
}
