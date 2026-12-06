using System;
using PENet;
using ProtoBuf;

namespace PEProtocal
{
    [ProtoContract]
    public class GameMsg : PEMsg
    {
        [ProtoMember(4)]
        public ReqLogin reqLogin;
        [ProtoMember(5)]
        public RspLogin rspLogin;
        [ProtoMember(6)]
        public ReqName reqName;
        [ProtoMember(7)]
        public RspName rspName;
        [ProtoMember(8)]
        public ReqGuide reqGuide;
        [ProtoMember(9)]
        public RspGuide rspGuide;
        [ProtoMember(10)]
        public ReqStrong reqStrong;
        [ProtoMember(11)]
        public RspStrong rspStrong;
        [ProtoMember(12)]
        public RspChat rspChat;
        [ProtoMember(13)]
        public ReqChat reqChat;
        [ProtoMember(14)]
        public ReqBuy reqBuy;
        [ProtoMember(15)]
        public RspBuy rspBuy;
        [ProtoMember(16)]
        public PushPower pushPower;
        [ProtoMember(17)]
        public ReqTakeTaskReward reqTakeTaskReward;
        [ProtoMember(18)]
        public RspTakeTaskReward rspTakeTaskReward;
        [ProtoMember(19)]
        public PushTaskPrgs pushTaskPrgs;
        [ProtoMember(20)]
        public ReqFBFight reqFBFight;
        [ProtoMember(21)]
        public RspFBFight rspFBFight;
        [ProtoMember(22)]
        public ReqFBFightEnd reqFBFightEnd;
        [ProtoMember(23)]
        public RspFBFightEnd rspFBFightEnd;
    }

    [ProtoContract]
    public class ReqLogin
    {
        [ProtoMember(1)]
        public string account;
        [ProtoMember(2)]
        public string password;
    }
    [ProtoContract]
    public class RspLogin
    {
        [ProtoMember(1)]
        public PlayerData playerData;
    }
    [ProtoContract]
    public class ReqName
    {
        [ProtoMember(1)]
        public string name;
    }
    [ProtoContract]
    public class RspName
    {
        [ProtoMember(1)]
        public string name;
    }
    [ProtoContract]
    public class ReqGuide
    {
        [ProtoMember(1)]
        public int guideid;
    }
    [ProtoContract]
    public class RspGuide
    {
        [ProtoMember(1)]
        public int guideid;
        [ProtoMember(2)]
        public int coin;
        [ProtoMember(3)]
        public int lv;
        [ProtoMember(4)]
        public int exp;
    }
    [ProtoContract]
    public class ReqStrong
    {
        [ProtoMember(1)]
        public int pos;
    }
    [ProtoContract]
    public class RspStrong
    {
        [ProtoMember(1)]
        public int coin;
        [ProtoMember(2)]
        public int crystal;
        [ProtoMember(3)]
        public int hp;
        [ProtoMember(4)]
        public int ad;
        [ProtoMember(5)]
        public int ap;
        [ProtoMember(6)]
        public int addef;
        [ProtoMember(7)]
        public int apdef;
        [ProtoMember(8)]
        public int[] strongArr;
    }

    [ProtoContract]
    public class ReqChat
    {
        [ProtoMember(1)]
        public string content;
    }
    [ProtoContract]
    public class RspChat
    {
        [ProtoMember(1)]
        public string name;
        [ProtoMember(2)]
        public string content;
    }
    [ProtoContract]
    public class ReqBuy
    {
        [ProtoMember(1)]
        public int type;
        [ProtoMember(2)]
        public int cost;
    }

    [ProtoContract]
    public class RspBuy
    {
        [ProtoMember(1)]
        public int type;
        [ProtoMember(2)]
        public int dimond;
        [ProtoMember(3)]
        public int coin;
        [ProtoMember(4)]
        public int power;
    }
    [ProtoContract]
    public class PushPower
    {
        [ProtoMember(1)]
        public int power;
    }
    [ProtoContract]
    public class ReqTakeTaskReward
    {
        [ProtoMember(1)]
        public int id;
    }
    [ProtoContract]
    public class RspTakeTaskReward
    {
        [ProtoMember(1)]
        public int coin;
        [ProtoMember(2)]
        public int lv;
        [ProtoMember(3)]
        public int exp;
        [ProtoMember(4)]
        public string[] taskArr;
    }
    [ProtoContract]
    public class PushTaskPrgs
    {
        [ProtoMember(1)]
        public string[] taskArr;
    }
    [ProtoContract]
    public class ReqFBFight
    {
        [ProtoMember(1)]
        public int FBid;
    }
    [ProtoContract]
    public class RspFBFight
    {
        [ProtoMember(1)]
        public int FBid;
        [ProtoMember(2)]
        public int power;
    }
    [ProtoContract]
    public class ReqFBFightEnd
    {
        [ProtoMember(1)]
        public bool win;
        [ProtoMember(2)]
        public int fbid;
        [ProtoMember(3)]
        public int resthp;
        [ProtoMember(4)]
        public int costtime;
    }

    [ProtoContract]
    public class RspFBFightEnd
    {
        [ProtoMember(1)]
        public bool win;
        [ProtoMember(2)]
        public int fbid;
        [ProtoMember(3)]
        public int resthp;
        [ProtoMember(4)]
        public int costtime;

        //副本奖励
        [ProtoMember(5)]
        public int coin;
        [ProtoMember(6)]
        public int lv;
        [ProtoMember(7)]
        public int exp;
        [ProtoMember(8)]
        public int crystal;
        [ProtoMember(9)]
        public int fuben;
    }







    [ProtoContract]
    public class PlayerData
    {
        [ProtoMember(1)]
        public int id;

        [ProtoMember(2)]
        public string name;

        [ProtoMember(3)]
        public int lv;

        [ProtoMember(4)]
        public int exp;

        [ProtoMember(5)]
        public int power;

        [ProtoMember(6)]
        public int coin;

        [ProtoMember(7)]
        public int diamond;
        [ProtoMember(8)]
        public int crystal;
        [ProtoMember(9)]
        public int hp;
        [ProtoMember(10)]
        public int ad;//物理攻击
        [ProtoMember(11)]
        public int ap;//魔法攻击
        [ProtoMember(12)]
        public int addef;//物理防御
        [ProtoMember(13)]
        public int apdef;//魔法防御
        [ProtoMember(14)]
        public int dodge;//闪避概率
        [ProtoMember(15)]
        public int pierce;//穿透比率
        [ProtoMember(16)]
        public int critical;//暴击概率
        [ProtoMember(17)]
        public int guideid;
        [ProtoMember(18)]
        public int[] strongArr;
        [ProtoMember(19)]
        public long time;
        [ProtoMember(20)]
        public string[] taskArr;
        [ProtoMember(21)]
        public int fuben;
    }

    //消息请求头中的错误码 用于服务器返回给客户端的错误码
    public enum ErrorCode
    {
        None = 0,//没有错误

        AcctIsOnline,//账号已经上线
        WrongPass,//密码错误

        NameIsExist, //名字已经存在

        UpdateDBError,//更新数据库错误
        ServerDataError, //数据异常
        ClientDataError,//客户端数据异常

        LackLevel,
        LackCoin,
        LackCrystal,
        LackDiamond,
        LackPower,
    }

    //消息请求头中的消息类型标识 用于识别消息的类型
    public enum CMD
    {
        None = 0,

        //登录相关100
        ReqLogin = 101,
        RspLogin = 102,
        ReqName = 103,
        RspName = 104,

        //引导相关
        ReqGuide = 200,
        RspGuide = 201,
        ReqStrong = 203,
        RspStrong = 204,

        ReqChat = 205,
        RspChat = 206,

        ReqBuy = 207,
        RspBuy = 208,

        PushPower = 209,

        ReqTakeTaskReward = 210,
        RspTakeTaskReward = 211,

        PshTaskPrgs = 212,

        ReqFBFight = 301,
        RspFBFight = 302,

        ReqFBFightEnd = 303,
        RspFBFightEnd = 304,
    }


    public class SrvCfg
    {
        public const string srvIP = "127.0.0.1";
        public const int srvPort = 8080;
    }

}
