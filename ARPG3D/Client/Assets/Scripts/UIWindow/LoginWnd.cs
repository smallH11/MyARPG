using PEProtocal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoginWnd : WindowRoot
{
    public InputField inputField_Account;
    public InputField inputField_Password;
    public Button btn_EnterGame;
    public Button btn_Notice;

    protected override void InitWnd()
    {
        base.InitWnd();
        if(PlayerPrefs.HasKey("Account") && PlayerPrefs.HasKey("Password"))
        {
            inputField_Account.text = PlayerPrefs.GetString("Account");
            inputField_Password.text = PlayerPrefs.GetString("Password");
        }
        else
        {
            inputField_Account.text = "";
            inputField_Password.text = "";
        }



        btn_Notice.onClick.AddListener(() =>
        {
            audioSvc.PlayUIMusic(Constants.UIClickBtn);
            //敬请期待的提示窗口
            GameRoot.AddTips("功能正在开发中...");
        });
    }

    public void OnClick_EnterGame()
    {
        audioSvc.PlayUIMusic(Constants.UILoginBtn);
        string _account = inputField_Account.text;
        string _password = inputField_Password.text;
        if (_account != "" && _password != "")
        {
            PlayerPrefs.SetString("Account", _account);
            PlayerPrefs.SetString("Password", _password);

            //向服务器请求登录
            GameMsg gameMsg = new GameMsg
            {
                cmd = (int)CMD.ReqLogin,
                reqLogin = new ReqLogin
                {
                    account = _account,
                    password = _password
                }
            };
            netSvc.SendMsg(gameMsg);

        }
        else
        {
            //发出动态提示
            GameRoot.AddTips("账号或密码为空");
        }
    }
}
