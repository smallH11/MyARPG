using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

//常量配置


public enum TxtColor
{
    Red,
    Green,
    Blue,
    Yellow
}
public enum DamageType
{
    None,
    AD = 1,
    AP = 2
}
public enum EntityType
{
    None,
    Player,
    Monster
}

public enum EntityState
{
    None,
    BatiState,//霸体状态:不可控制，可受伤害
    //待实现
}

public enum MonsterType
{
    None,
    Normal = 1,
    Boss = 2
}


public class Constants
{
    private const string ColorRed = "<color=#FF0000FF>";
    private const string ColorGreen = "<color=#00FF00FF>";
    private const string ColorBlue = "<color=#00B4FFFF>";
    private const string ColorYellow = "<color=#FFFF00FF>";
    private const string ColorEnd = "</color>";

    public static string Color(string str, TxtColor c)
    {
        string result = "";
        switch (c)
        {
            case TxtColor.Red:
                result = ColorRed + str + ColorEnd;
                break;
            case TxtColor.Green:
                result = ColorGreen + str + ColorEnd;
                break;
            case TxtColor.Blue:
                result = ColorBlue + str + ColorEnd;
                break;
            case TxtColor.Yellow:
                result = ColorYellow + str + ColorEnd;
                break;
        }
        return result;
    }


    //登录场景的名称
    public const string SceneLogin = "SceneLogin";

    //public const string SceneMainCity = "SceneMainCity";
    public const int MainCityMapID = 10000;

    //音效名称
    public const string BGLogin = "loginScene";
    public const string BGMainCity = "mainCity";
    public const string BGHuangYe = "bgHuangYe";
    public const string AssassinHit = "assassin_Hit";

    //登录按钮音效
    public const string UILoginBtn = "uiLoginBtn";

    //常规UI点击音效
    public const string UIClickBtn = "uiClickBtn";
    public const string UIExtenBtn = "uiExtenBtn";
    public const string UIOpenPage = "uiOpenPage";
    public const string FBItemEnter = "fbitem";

    public const string FBLose = "fblose";
    public const string FBLogoEnter = "fbwin";

    //屏幕标准宽高
    public const int ScreenStandardWidth = 1920;
    public const int ScreenStandardHeight = 1080;
    //摇杆点标准距离
    public const int ScreenOPDis = 90;

    //混合参数
    public const int BlendIdle = 0;
    public const int BlendWalk = 1;


    //Action触发参数
    public const int ActionDefault = -1;
    public const int ActionBorn = 0;
    public const int ActionDie = 100;
    public const int ActionHit = 101;


    public const int DieAniLength = 5000;


    //角色移动速度
    public const int PlayerMoveSpeed = 8;
    public const int MonsterMoveSpeed = 4;

    //运动平滑加速度
    public const float AccelerSpeed = 5;
    public static float AccelerHPSpeed = 0.3F;

    //普攻连招有效间隔
    public static int ComboSpace = 500;


    //自动引导任务相关的非玩家角色
    public const int NPCWiseMan = 0;
    public const int NPCGeneral = 1;
    public const int NPCArtisan = 2;
    public const int NPCTrader = 3;
}
