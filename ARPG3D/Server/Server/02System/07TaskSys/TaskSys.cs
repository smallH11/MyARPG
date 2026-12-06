using PEProtocal;
using System;

namespace Server
{
    public class TaskSys
    {
        private static TaskSys instance = null;
        public static TaskSys Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new TaskSys();
                }
                return instance;
            }
        }
        private CacheSvc cacheSvc = null;
        private CfgSvc cfgSvc = null;

        public void Init()
        {
            cacheSvc = CacheSvc.Instance;
            cfgSvc = CfgSvc.Instance;
            PECommon.Log("TaskSys Init Done.");
        }
        public void ReqTakeTaskReward(MsgPack msgPack)
        {
            ReqTakeTaskReward data = msgPack.msg.reqTakeTaskReward;
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.RspTakeTaskReward
            };
            PlayerData playerData = cacheSvc.GetPlayerDataBySession(msgPack.session);
            TaskRewardCfg trc = cfgSvc.GetTaskRewardCfg(data.id);
            TaskRewardData trd = CalcTaskRewardData(playerData, data.id);
            if(trd.prgs == trc.count && !trd.taked)
            {
                playerData.coin += trc.coin;
                PECommon.CalcExp(playerData, trc.exp);
                trd.taked = true;
                //更新任务进度数据
                CalcTaskArr(playerData, trd);

                if (!cacheSvc.UpdatePlayerData(playerData.id, playerData))
                {
                    gameMsg.err = (int)ErrorCode.UpdateDBError;
                }
                else
                {
                    RspTakeTaskReward rspTakeTaskReward = new RspTakeTaskReward
                    {
                        coin = playerData.coin,
                        lv = playerData.lv,
                        exp = playerData.exp,
                        taskArr = playerData.taskArr
                    };
                    gameMsg.rspTakeTaskReward = rspTakeTaskReward;
                }
            }
            else
            {
                gameMsg.err = (int)ErrorCode.ClientDataError;
            }
            msgPack.session.SendMsg(gameMsg);
        }


        public TaskRewardData CalcTaskRewardData(PlayerData playerData, int id)
        {
            TaskRewardData taskRewardData = null;
            for(int i = 0; i < playerData.taskArr.Length; i++)
            {
                string[] taskInfo = playerData.taskArr[i].Split('|');
                if (int.Parse(taskInfo[0]) == id)
                {
                    taskRewardData = new TaskRewardData
                    {
                        ID = int.Parse(taskInfo[0]),
                        prgs = int.Parse(taskInfo[1]),
                        taked = taskInfo[2].Equals("1")
                    };
                    break;
                }
            }
            return taskRewardData;
        }
        public void CalcTaskArr(PlayerData pd, TaskRewardData trd)
        {
            string result = trd.ID + "|" + trd.prgs + '|' + (trd.taked ? 1 : 0);
            int index = -1;
            for (int i = 0; i < pd.taskArr.Length; i++)
            {
                string[] taskinfo = pd.taskArr[i].Split('|');
                if (int.Parse(taskinfo[0]) == trd.ID)
                {
                    index = i;
                    break;
                }
            }
            pd.taskArr[index] = result;
        }
        public void CalcTaskPrgs(PlayerData playerData, int id)
        {
            TaskRewardData taskRewardData = CalcTaskRewardData(playerData, id);
            TaskRewardCfg taskRewardCfg = cfgSvc.GetTaskRewardCfg(id);

            if(taskRewardData.prgs < taskRewardCfg.count)
            {
                taskRewardData.prgs += 1;
                CalcTaskArr(playerData, taskRewardData);

                ServerSession session = cacheSvc.GetOnlineServersession(playerData.id);
                if (session != null)
                {
                    session.SendMsg(new GameMsg
                    {
                        cmd = (int)CMD.PshTaskPrgs,
                        pushTaskPrgs = new PushTaskPrgs
                        {
                            taskArr = playerData.taskArr
                        }
                    });
                }
            }

        }
        public PushTaskPrgs GetTaskPrgs(PlayerData pd, int tid)
        {
            TaskRewardData trd = CalcTaskRewardData(pd, tid);
            TaskRewardCfg trc = cfgSvc.GetTaskRewardCfg(tid);

            if (trd.prgs < trc.count)
            {
                trd.prgs += 1;
                //更新任务进度
                CalcTaskArr(pd, trd);

                return new PushTaskPrgs
                {
                    taskArr = pd.taskArr
                };
            }
            else
            {
                return null;
            }
        }
    }
}
