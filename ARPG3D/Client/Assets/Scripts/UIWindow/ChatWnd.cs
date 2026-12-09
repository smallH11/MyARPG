using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChatWnd : WindowRoot
{
    public Image Img_BtnWorld;
    public Image Img_BtnTeam;
    public Image Img_BtnFriend;

    public InputField inputField_Send;
    public Text Text_Content;

    private int chatType;
    private List<string> chatList = new List<string>();
    protected override void InitWnd()
    {
        base.InitWnd();

        chatType = 1;
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (chatType == 1)
        {
            string chatMsg = "";
            if (chatList.Count > 0)
            {
                for (int i = 0; i < chatList.Count; i++)
                {
                    chatMsg += chatList[i] + "\n";
                }
            }
            else
            {
                chatMsg += "暂无消息";
            }

            SetText(Text_Content, chatMsg);

            SetSprite(Img_BtnWorld, "ResNewImages/Main Buttons/Button 3 Clicked Color");
            SetSprite(Img_BtnTeam, "ResNewImages/Main Buttons/Button 3 Normal");
            SetSprite(Img_BtnFriend, "ResNewImages/Main Buttons/Button 3 Normal");
        }
        else if (chatType == 2)
        {
            SetText(Text_Content, "尚未加入公会");
            SetSprite(Img_BtnWorld, "ResNewImages/Main Buttons/Button 3 Normal");
            SetSprite(Img_BtnTeam, "ResNewImages/Main Buttons/Button 3 Clicked Color");
            SetSprite(Img_BtnFriend, "ResNewImages/Main Buttons/Button 3 Normal");
        }
        else if (chatType == 3)
        {
            SetText(Text_Content, "暂无好友信息");
            SetSprite(Img_BtnWorld, "ResNewImages/Main Buttons/Button 3 Normal");
            SetSprite(Img_BtnTeam, "ResNewImages/Main Buttons/Button 3 Normal");
            SetSprite(Img_BtnFriend, "ResNewImages/Main Buttons/Button 3 Clicked Color");
        }
    }
    public void OnClick_BtnWorld()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        chatType = 1;
        RefreshUI();
    }
    public void OnClick_BtnTeam()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        chatType = 2;
        RefreshUI();
    }
    public void OnClick_BtnFriend()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        chatType = 3;
        RefreshUI();
    }

    public void OnClick_Close()
    {
        audioSvc.PlayUIMusic(Constants.UIClickBtn);
        chatType = 1;
        SetWndState(false);
    }

    private bool canSend = true;
    public void OnClick_Send()
    {
        if (!canSend)
        {
            GameRoot.AddTips("聊天消息每5秒钟才能发送一条");
            return;
        }
        if (inputField_Send.text != null && inputField_Send.text != "" && inputField_Send.text != " ")
        {
            if (inputField_Send.text.Length > 15)
            {
                GameRoot.AddTips("输入信息不能超过15个字");
            }
            else
            {
                GameMsg gameMsg = new GameMsg
                {
                    cmd = (int)CMD.ReqChat,
                    reqChat = new ReqChat
                    {
                        content = inputField_Send.text
                    }
                };
                inputField_Send.text = "";
                netSvc.SendMsg(gameMsg);

                canSend = false;

                timerSvc.AddTimeTask((int tim) =>
                {
                    canSend = true;
                }, 5, PETimeUnit.Second);
            }
        }
        else
        {
            GameRoot.AddTips("尚未输入聊天信息");
        }
    }

    public void AddChatList(string name, string content)
    {
        chatList.Add(Constants.Color(name + ":", TxtColor.Blue) + content);
        if (chatList.Count > 20)
        {
            chatList.RemoveAt(0);
        }
        if (GetWndState())
        {
            RefreshUI();
        }

    }

}
