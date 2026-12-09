using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

// Editor authoring utility. The shipped screen is a normal, fully serialized UGUI prefab.
public static class BattleEndLayoutUpgrade
{
    static readonly Color Ink = new Color(.14f,.24f,.23f);
    static readonly Color Muted = new Color(.42f,.47f,.43f);
    static readonly Color Gold = new Color(.65f,.51f,.29f);
    static Font Font => AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/ResFonts/fSimpleRound.ttf");
    static RectTransform Rect(string name, Transform parent, float x,float y,float w,float h)
    {
        var g=new GameObject(name,typeof(RectTransform)); g.layer=5;
        var r=g.GetComponent<RectTransform>(); r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);
        r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);return r;
    }
    static Image Box(string name,Transform p,float x,float y,float w,float h,Color c)
    {
        var im=Rect(name,p,x,y,w,h).gameObject.AddComponent<Image>();im.color=c;im.raycastTarget=false;return im;
    }
    static Text Label(string name,Transform p,string value,float x,float y,float w,float h,int size,Color c)
    {
        var t=Rect(name,p,x,y,w,h).gameObject.AddComponent<Text>(); t.font=Font;t.text=value;t.fontSize=size;
        t.color=c;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;t.supportRichText=false;
        t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;
    }
    static Sprite Sprite(string path)
    {
        var imp=AssetImporter.GetAtPath(path) as TextureImporter;
        if(imp && imp.textureType!=TextureImporterType.Sprite){imp.textureType=TextureImporterType.Sprite;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.SaveAndReimport();}
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static Image Art(string name,Transform p,string path,float x,float y,float w,float h)
    {
        var im=Box(name,p,x,y,w,h,Color.white);im.sprite=Sprite(path);im.preserveAspect=true;return im;
    }
    static Button Button(string name,Transform p,string text,float x,float y,float w,bool primary)
    {
        var im=Box(name,p,x,y,w,68,primary?Ink:new Color(.91f,.90f,.85f));im.raycastTarget=true;
        var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;
        var colors=b.colors;colors.highlightedColor=new Color(.85f,.91f,.86f);colors.pressedColor=new Color(.7f,.78f,.72f);b.colors=colors;
        Label("Label",im.transform,text,0,0,w-28,60,26,primary?new Color(.99f,.96f,.85f):Ink);
        return b;
    }
    static Text Reward(Transform p,string name,string path,float x,Color accent)
    {
        var c=Box(name+"Card",p,x,0,224,180,new Color(.94f,.93f,.88f));
        Box("Accent",c.transform,0,89,224,2,accent);
        Art("Icon",c.transform,path,-57,20,88,80);
        Label("Name",c.transform,name,42,22,102,40,23,Muted);
        return Label("Amount",c.transform,"—",0,-51,204,48,34,Ink);
    }
    public static string Upgrade()
    {
        var w=Object.FindObjectOfType<BattleEndWnd>(true);
        if(!w) return "BattleEndWnd not found";
        Undo.RegisterFullObjectHierarchyUndo(w.gameObject,"Redesign battle result");
        if(PrefabUtility.IsPartOfPrefabInstance(w)) PrefabUtility.UnpackPrefabInstance(w.gameObject,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        while(w.transform.childCount>0) Object.DestroyImmediate(w.transform.GetChild(0).gameObject);
        var root=w.GetComponent<Image>();root.sprite=null;root.color=new Color(.035f,.085f,.08f,.82f);root.raycastTarget=true;
        var panel=Box("ResultPanel",w.transform,0,0,1280,820,new Color(.975f,.963f,.924f));
        w.PanelGroup=panel.gameObject.AddComponent<CanvasGroup>();
        Box("TopRule",panel.transform,0,409,1280,2,Gold);
        Box("BottomRule",panel.transform,0,-409,1280,2,Gold);
        Box("LeftField",panel.transform,-454,0,372,816,new Color(.12f,.23f,.22f));
        Box("LeftRule",panel.transform,-269,0,1,760,new Color(.75f,.65f,.43f,.6f));
        Label("Brand",panel.transform,"逐 风 剑 旅",-454,334,320,40,25,new Color(.83f,.77f,.6f));
        w.Trans_Emblem=Art("VictoryEmblem",panel.transform,"Assets/Resources/ResNewImages/BattleEnd/VictoryEmblem.png",-454,77,310,340).transform;
        w.Text_StateMark=Label("StateMark",panel.transform,"休",-454,77,310,300,120,new Color(.83f,.77f,.6f));
        Label("Journey",panel.transform,"每一次交锋\n皆是新的成长",-454,-183,310,90,26,new Color(.87f,.86f,.75f));
        Label("SideCaption",panel.transform,"B A T T L E   R E P O R T",-454,-338,330,36,16,new Color(.66f,.71f,.63f));
        w.Text_Title=Label("Title",panel.transform,"挑战成功",180,285,780,84,56,Ink);
        w.Text_Subtitle=Label("Subtitle",panel.transform,"荒野遗迹  ·  关卡完成",180,218,780,40,24,Muted);
        w.Text_StateMessage=Label("StateMessage",panel.transform,"",180,-16,728,230,30,Muted);
        Box("Divider",panel.transform,180,172,728,1,new Color(.65f,.62f,.49f,.4f));
        w.Trans_Stats=Rect("BattleStats",panel.transform,180,106,728,100);
        Label("TimeLabel",w.Trans_Stats,"通关用时",-183,29,320,34,21,Muted);
        Label("HPLabel",w.Trans_Stats,"剩余生命",183,29,320,34,21,Muted);
        Box("StatDivider",w.Trans_Stats,0,0,1,66,new Color(.65f,.62f,.49f,.4f));
        w.Text_time=Label("TimeValue",w.Trans_Stats,"01:08",-183,-16,320,52,38,Ink);
        w.Text_hp=Label("HPValue",w.Trans_Stats,"2,569",183,-16,320,52,38,Ink);
        w.Trans_Reward=Rect("Rewards",panel.transform,180,-90,728,220);
        w.Text_reward=Label("RewardHeading",w.Trans_Reward,"本 次 获 得",0,126,720,40,22,Gold);
        w.Text_Coin=Reward(w.Trans_Reward,"金币","Assets/Resources/ResNewImages/AncientGoldCoins.png",-250,Gold);
        w.Text_Exp=Reward(w.Trans_Reward,"经验","Assets/Resources/ResNewImages/AncientEXP-Flowing.png",0,new Color(.3f,.55f,.43f));
        w.Text_Crystal=Reward(w.Trans_Reward,"水晶","Assets/Resources/ResNewImages/AncientCrystals.png",250,new Color(.38f,.52f,.67f));
        w.Text_Hint=Label("Hint",panel.transform,"奖励已结算至背包",180,-219,728,34,19,Muted);
        w.Btn_Exit=Button("Btn_Exit",panel.transform,"返回主城",-12,-298,320,false);
        w.Btn_Sure=Button("Btn_Sure",panel.transform,"继续挑战",372,-298,320,true);
        w.Btn_Close=Button("Btn_Close",panel.transform,"×",591,361,50,false);
        UnityEventTools.AddPersistentListener(w.Btn_Exit.onClick,w.OnClick_Exit);
        UnityEventTools.AddPersistentListener(w.Btn_Sure.onClick,w.OnClick_Sure);
        UnityEventTools.AddPersistentListener(w.Btn_Close.onClick,w.OnClick_Close);
        w.Anim_reward=null;
        w.ApplyPresentation(FBEndType.Win,new MapCfg{mapName="荒野遗迹",coin=980,exp=1250,crystal=48},68,2569);
        EditorUtility.SetDirty(w);
        PrefabUtility.SaveAsPrefabAssetAndConnect(w.gameObject,"Assets/Resources/PrefabUI/BattleEnd_Wnd.prefab",InteractionMode.AutomatedAction);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(w.gameObject.scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(w.gameObject.scene);
        AssetDatabase.SaveAssets();return "BattleEnd prefab and current scene saved";
    }
}
