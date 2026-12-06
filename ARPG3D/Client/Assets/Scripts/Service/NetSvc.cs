using PENet;
using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetSvc : MonoBehaviour
{
    //单例模式
    private static NetSvc instance = null;
    public static NetSvc Instance => instance;

    //用于与服务器连接
    PESocket<ClientSession, GameMsg> skt = null;

    //GameMsg的消息队列
    private Queue<GameMsg> msgQue = new Queue<GameMsg>();
    private static readonly string obj = "lock"; //给GameMsg消息队列的锁

    public void InitSvc()
    {
        instance = this;

        skt = new PESocket<ClientSession, GameMsg>();

        skt.SetLog(true, (string msg, int lv) =>
        {
            switch (lv)
            {
                case 0:
                    msg = "Log:" + msg;
                    Debug.Log(msg);
                    break;
                case 1:
                    msg = "Warn:" + msg;
                    Debug.LogWarning(msg);
                    break;
                case 2:
                    msg = "Error:" + msg;
                    Debug.LogError(msg);
                    break;
                case 3:
                    msg = "Info:" + msg;
                    Debug.Log(msg);
                    break;
            }
        });
        skt.StartAsClient(SrvCfg.srvIP, SrvCfg.srvPort);
        PECommon.Log("Init NetSvc...");
    }

    //将新消息加入GameMsg的消息队列
    public void AddNetPkg(GameMsg gameMsg)
    {
        lock (obj)
        {
            msgQue.Enqueue(gameMsg);
        }
    }

    private void Update()
    {
        //从GameMsg的队列中取出消息
        if (msgQue.Count > 0)
        {
            lock (obj)
            {
                GameMsg gameMsg = msgQue.Dequeue();
                ProcessMsg(gameMsg);
            }
        }
    }

    //对GameMsg队列中的消息进行处理
    private void ProcessMsg(GameMsg msg)
    {
        if (msg.err != (int)ErrorCode.None)
        {
            switch ((ErrorCode)msg.err)
            {
                case ErrorCode.ServerDataError:
                    PECommon.Log("服务器数据异常", PEProtocal.LogType.Error);
                    GameRoot.AddTips("客户端数据异常");
                    break;
                case ErrorCode.UpdateDBError:
                    PECommon.Log("数据库更新异常", PEProtocal.LogType.Error);
                    GameRoot.AddTips("网络不稳定");
                    break;
                case ErrorCode.ClientDataError:
                    PECommon.Log("客户端数据异常", PEProtocal.LogType.Error);
                    break;
                case ErrorCode.AcctIsOnline:
                    GameRoot.AddTips("当前账号已经上线");
                    break;
                case ErrorCode.WrongPass:
                    GameRoot.AddTips("密码错误");
                    break;
                case ErrorCode.LackLevel:
                    GameRoot.AddTips("角色等级不够");
                    break;
                case ErrorCode.LackCoin:
                    GameRoot.AddTips("金币数量不够");
                    break;
                case ErrorCode.LackCrystal:
                    GameRoot.AddTips("水晶数量不够");
                    break;
                case ErrorCode.LackDiamond:
                    GameRoot.AddTips("钻石数量不够");
                    break;
                case ErrorCode.LackPower:
                    GameRoot.AddTips("体力值不够");
                    break;
            }
            return;
        }
        switch ((CMD)msg.cmd)
        {
            case CMD.RspLogin:
                LoginSys.Instance.RspLogin(msg);
                break;
            case CMD.RspName:
                LoginSys.Instance.RspName(msg);
                break;
            case CMD.RspGuide:
                MainCitySys.Instance.RspGuide(msg);
                break;
            case CMD.RspStrong:
                MainCitySys.Instance.RspStrong(msg);
                break;
            case CMD.RspChat:
                MainCitySys.Instance.RspChat(msg);
                break;
            case CMD.RspBuy:
                MainCitySys.Instance.RspBuy(msg);
                break;
            case CMD.PushPower:
                MainCitySys.Instance.PushPower(msg);
                break;
            case CMD.RspTakeTaskReward:
                MainCitySys.Instance.RspTakeTaskReward(msg);
                break;
            case CMD.PshTaskPrgs:
                MainCitySys.Instance.PshTaskPrgs(msg);
                break;
            case CMD.RspFBFight:
                FubenSys.Instance.RspFBFight(msg);
                break;
            case CMD.RspFBFightEnd:
                BattleSys.Instance.RspFBFightEnd(msg);
                break;
        }
    }

    //发送消息
    public void SendMsg(GameMsg gameMsg)
    {
        if (skt.session != null)
        {
            skt.session.SendMsg(gameMsg);
        }
        else
        {
            GameRoot.AddTips("服务器未连接");
            InitSvc();
        }

    }
}
