using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//功能：登录注册业务系统
public class LoginSys : SystemRoot
{
    //单例模式
    private static LoginSys instance = null;
    public static LoginSys Instance => instance;

    //登录界面
    public LoginWnd loginWnd;
    //角色选择界面
    public CreateWnd createWnd;

    //初始化该脚本
    public override void InitSys()
    {
        base.InitSys();
        instance = this;
        PECommon.Log("Init LoginSys...");
    }

    //进入登录场景
    public void EnterLogin()
    {
        Debug.Log("EnterLogin");
        //加载登录场景
        resSvc.AsyncLoadScene(Constants.SceneLogin,()=>
        {
            Debug.Log("加载完成");
            loginWnd.SetWndState();
            audioSvc.PlayBGMusic(Constants.BGLogin);
        });
    }

    //处理服务器发来的登录消息
    public void RspLogin(GameMsg gameMsg)
    {
        //登陆成功提示
        GameRoot.AddTips("登录成功");
        GameRoot.Instance.SetPlayerData(gameMsg.rspLogin);

        if(gameMsg.rspLogin.playerData.name == "")
        {
            //选角色面板显示
            createWnd.SetWndState(true);
        }
        else
        {
            //进入主城中
            MainCitySys.Instance.EnterMainCity();
        }

        loginWnd.SetWndState(false);
    }

    //处理服务器发来的名字消息
    public void RspName(GameMsg gameMsg)
    {
        GameRoot.Instance.SetPlayerName(gameMsg.rspName.name);

        //TODO
        //跳转场景进入主城
        MainCitySys.Instance.EnterMainCity();
        //打开主城的界面

        //关闭创建界面
        createWnd.SetWndState(false);
    }
}
