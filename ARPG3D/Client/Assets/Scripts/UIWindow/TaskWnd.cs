using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TaskWnd : WindowRoot
{
    public Transform Trans_Content;
    private PlayerData playerData = null;
    private List<TaskRewardData> List_TaskRewardData = new List<TaskRewardData>();
    protected override void InitWnd()
    {
        base.InitWnd();
        playerData = GameRoot.Instance.PlayerData;
        RefreshUI();
    }

    public void RefreshUI()
    {
        List_TaskRewardData.Clear();
        List<TaskRewardData> todoLst = new List<TaskRewardData>();
        List<TaskRewardData> doneLst = new List<TaskRewardData>();

        for (int i = 0; i < playerData.taskArr.Length; i++)
        {
            string[] taskInfo = playerData.taskArr[i].Split('|');
            TaskRewardData taskRewardData = new TaskRewardData
            {
                ID = int.Parse(taskInfo[0]),
                prgs = int.Parse(taskInfo[1]),
                taked = taskInfo[2].Equals("1")
            };
            if (taskRewardData.taked)
            {
                doneLst.Add(taskRewardData);
            }
            else
            {
                todoLst.Add(taskRewardData);
            }
        }

        List_TaskRewardData.AddRange(todoLst);
        List_TaskRewardData.AddRange(doneLst);

        for (int i = 0; i < Trans_Content.childCount; i++)
        {
            GameObject oldItem = Trans_Content.GetChild(i).gameObject;
            // Destroy is deferred until the end of the frame; exclude old rows from layout now.
            oldItem.SetActive(false);
            Destroy(oldItem);
        }

        for (int i = 0; i < List_TaskRewardData.Count; i++)
        {
            GameObject obj = resSvc.LoadPrefab(PathDefine.TaskItemPrefab, true);
            obj.transform.SetParent(Trans_Content, false);
            obj.transform.localScale = Vector3.one;
            obj.name = "taskItem_" + i;

            TaskRewardData trd = List_TaskRewardData[i];
            TaskRewardCfg trc = resSvc.GetTaskRewardCfg(trd.ID);

            SetText(GetTrans(obj.transform, "Text_Name"), trc.name);
            SetText(GetTrans(obj.transform, "Text_Program"), trd.prgs + "/" + trc.count);
            SetText(GetTrans(obj.transform, "Text_Exp"), trc.exp);
            SetText(GetTrans(obj.transform, "Text_Coin"), trc.coin);

            Image Img_Prgs = GetTrans(obj.transform, "Img_Slider").GetComponent<Image>();
            float prgsValue = trd.prgs * 1.0f / trc.count;
            Img_Prgs.fillAmount = prgsValue;

            Button btn = GetTrans(obj.transform, "Btn_Take").GetComponent<Button>();
            btn.onClick.AddListener(() =>
                {
                    OnClick_Take(obj.name);
                });
            Transform Trans_Taked = GetTrans(obj.transform, "Img_Taked");
            if(trd.taked)
            {
                btn.interactable = false;
                SetActive(Trans_Taked, true);
            }
            else
            {
                SetActive(Trans_Taked, false);
                if (trd.prgs == trc.count)
                {
                    btn.interactable = true;
                }
                else
                {
                    btn.interactable = false;
                }
            }
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)Trans_Content);
    }
    public void OnClick_Take(string name)
    {
        string[] nameArr = name.Split('_');
        int index = int.Parse(nameArr[1]);
        GameMsg msg = new GameMsg
        {
            cmd = (int)CMD.ReqTakeTaskReward,
            reqTakeTaskReward = new ReqTakeTaskReward
            {
                id = List_TaskRewardData[index].ID
            }
        };

        netSvc.SendMsg(msg);

        TaskRewardCfg trc = resSvc.GetTaskRewardCfg(List_TaskRewardData[index].ID);
        int coin = trc.coin;
        int exp = trc.exp;
        GameRoot.AddTips(Constants.Color("获得奖励：", TxtColor.Blue) + Constants.Color(" 金币 +" + coin + " 经验 +" + exp, TxtColor.Green));
    }
    public void OnClick_CloseBtn()
    {
        SetWndState(false);
    }
}
