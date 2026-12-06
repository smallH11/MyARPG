using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PEProtocal;

public class CreateWnd : WindowRoot
{
    public InputField inputField_Name;
    public Button btn_RandomName;
    public Button btn_BeginGame;

    protected override void InitWnd()
    {
        base.InitWnd();

        inputField_Name.text = resSvc.GetRandomName(false);

        btn_RandomName.onClick.AddListener(() =>
        {
            audioSvc.PlayUIMusic(Constants.UIClickBtn);

            inputField_Name.text = resSvc.GetRandomName(false);
        });

        btn_BeginGame.onClick.AddListener(() =>
        {
            audioSvc.PlayUIMusic(Constants.UIClickBtn);

            if (inputField_Name.text != "")
            {
                //TODO
                //发送名字数据到服务器，登录主城
                GameMsg gameMsg = new GameMsg
                {
                    cmd = (int)CMD.ReqName,
                    reqName = new ReqName
                    {
                        name = inputField_Name.text
                    }
                };
                netSvc.SendMsg(gameMsg);
            }
            else
            {
                GameRoot.AddTips("当前名字不符合规范");
            }
        });
    }
}
