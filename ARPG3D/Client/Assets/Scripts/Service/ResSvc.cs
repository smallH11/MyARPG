using PEProtocal;
using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using UnityEngine.SceneManagement;

//功能：资源加载服务
public class ResSvc : MonoBehaviour
{
    //单例模式
    private static ResSvc instance = null;
    public static ResSvc Instance => instance;

    //初始化该脚本
    public void InitSvc()
    {
        Debug.Log("ResSvc...");
        instance = this;
        InitRandomNameConfig();
        InitMonsterCfg(PathDefine.MonsterCfg);
        InitMapCfg(PathDefine.MapCfg);
        InitAutoGuideCfg(PathDefine.GuideCfg);
        InitStrongCfg(PathDefine.StrongCfg);
        InitTaskRewardCfg(PathDefine.TaskRewardCfg);
        InitSkillActionCfg(PathDefine.SkillActionCfg);
        InitSkillCfg(PathDefine.SkillCfg);
        InitSkillMoveCfg(PathDefine.SkillMoveCfg);
    }

    //异步加载场景
    Action prgCB = null;
    public void AsyncLoadScene(string sceneName, Action action)
    {
        if (PlayerInputController.Instance != null)
            PlayerInputController.Instance.PrepareForSceneChange();
        //显示加载界面
        GameRoot.Instance.loadingWnd.SetWndState();

        AsyncOperation sceneAsyn = SceneManager.LoadSceneAsync(sceneName);

        prgCB = () =>
        {
            float value = sceneAsyn.progress;
            GameRoot.Instance.loadingWnd.SetProgress(value);
            if (sceneAsyn.progress == 1)
            {
                action?.Invoke();
                prgCB = null;
                sceneAsyn = null;
                GameRoot.Instance.loadingWnd.SetWndState(false);
            }
        };
    }
    private void Update()
    {
        prgCB?.Invoke();
    }

    //加载音乐，并且把加载过的音乐资源放入字典
    private Dictionary<string, AudioClip> Dic_AudioClip = new Dictionary<string, AudioClip>();
    public AudioClip LoadAudio(string path, bool isCache = false)
    {
        AudioClip audioClip = null;
        if (!Dic_AudioClip.TryGetValue(path, out audioClip))
        {
            audioClip = Resources.Load<AudioClip>(path);
            if (isCache)
            {
                Dic_AudioClip.Add(path, audioClip);
            }
        }
        return audioClip;
    }

    private Dictionary<string, GameObject> Dic_Obj = new Dictionary<string, GameObject>();
    public GameObject LoadPrefab(string path, bool cache = false)
    {
        GameObject prefab = null;
        if (!Dic_Obj.TryGetValue(path, out prefab))
        {
            prefab = Resources.Load<GameObject>(path);
            if (cache)
            {
                Dic_Obj.Add(path, prefab);
            }
        }

        GameObject obj = null;
        if (prefab != null)
        {
            obj = Instantiate(prefab);
        }
        return obj;
    }

    private Dictionary<string, Sprite> Dic_Sprite = new Dictionary<string, Sprite>();
    public Sprite LoadSprite(string path, bool cache = false)
    {
        Sprite sprite = null;
        if (!Dic_Sprite.TryGetValue(path, out sprite))
        {
            sprite = Resources.Load<Sprite>(path);
            if (cache)
            {
                Dic_Sprite.Add(path, sprite);
            }
        }
        return sprite;
    }


    //读取xml名字配置，用于随机组合名字
    private List<string> surnameList = new List<string>();
    private List<string> manList = new List<string>();
    private List<string> womanList = new List<string>();

    private void InitRandomNameConfig()
    {
        TextAsset xml = Resources.Load<TextAsset>(PathDefine.RDNameCfg);
        if (!xml)
        {
            Debug.LogError("xml file:" + PathDefine.RDNameCfg + " not exist");
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);
            XmlNodeList xmlNodeList = doc.SelectSingleNode("root").ChildNodes;
            for (int i = 0; i < xmlNodeList.Count; i++)
            {
                XmlElement xmlElement = xmlNodeList[i] as XmlElement;
                if (xmlElement.GetAttributeNode("ID") == null)
                {
                    continue;
                }
                int ID = Convert.ToInt32(xmlElement.GetAttributeNode("ID").InnerText);
                foreach (XmlElement e in xmlNodeList[i].ChildNodes)
                {
                    switch (e.Name)
                    {
                        case "surname":
                            surnameList.Add(e.InnerText);
                            break;
                        case "man":
                            manList.Add(e.InnerText);
                            break;
                        case "woman":
                            womanList.Add(e.InnerText);
                            break;
                    }
                }
            }
        }
    }

    //获取随机名字
    public string GetRandomName(bool isMan = true)
    {
        System.Random random = new System.Random();
        string randomName = surnameList[PETools.randomInt(0, surnameList.Count - 1)];
        if (isMan)
        {
            randomName += manList[PETools.randomInt(0, manList.Count - 1)];
        }
        else
        {
            randomName += womanList[PETools.randomInt(0, womanList.Count - 1)];
        }
        return randomName;
    }

    //读取xml地图配置，用于初始化地图
    private Dictionary<int, MapCfg> mapCfgDataDic = new Dictionary<int, MapCfg>();
    private void InitMapCfg(string path)
    {
        TextAsset xml = Resources.Load<TextAsset>(path);
        if (!xml)
        {
            PECommon.Log("xml file:" + path + " not exist", PEProtocal.LogType.Error);
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);

            XmlNodeList nodLst = doc.SelectSingleNode("root").ChildNodes;

            for (int i = 0; i < nodLst.Count; i++)
            {
                XmlElement ele = nodLst[i] as XmlElement;

                if (ele.GetAttributeNode("ID") == null)
                {
                    continue;
                }
                int ID = Convert.ToInt32(ele.GetAttributeNode("ID").InnerText);
                MapCfg mc = new MapCfg
                {
                    ID = ID,
                    monsterLst = new List<MonsterData>()
                };

                foreach (XmlElement e in nodLst[i].ChildNodes)
                {
                    switch (e.Name)
                    {
                        case "mapName":
                            mc.mapName = e.InnerText;
                            break;
                        case "sceneName":
                            mc.sceneName = e.InnerText;
                            break;
                        case "power":
                            mc.power = int.Parse(e.InnerText);
                            break;
                        case "mainCamPos":
                            {
                                string[] valArr = e.InnerText.Split(',');
                                mc.mainCamPos = new Vector3(float.Parse(valArr[0]), float.Parse(valArr[1]), float.Parse(valArr[2]));
                            }
                            break;
                        case "mainCamRote":
                            {
                                string[] valArr = e.InnerText.Split(',');
                                mc.mainCamRote = new Vector3(float.Parse(valArr[0]), float.Parse(valArr[1]), float.Parse(valArr[2]));
                            }
                            break;
                        case "playerBornPos":
                            {
                                string[] valArr = e.InnerText.Split(',');
                                mc.playerBornPos = new Vector3(float.Parse(valArr[0]), float.Parse(valArr[1]), float.Parse(valArr[2]));
                            }
                            break;
                        case "playerBornRote":
                            {
                                string[] valArr = e.InnerText.Split(',');
                                mc.playerBornRote = new Vector3(float.Parse(valArr[0]), float.Parse(valArr[1]), float.Parse(valArr[2]));
                            }
                            break;
                        case "monsterLst":
                            {
                                string[] valArr = e.InnerText.Split('#');
                                for (int waveIndex = 0; waveIndex < valArr.Length; waveIndex++)
                                {
                                    if (waveIndex == 0)
                                    {
                                        continue;
                                    }
                                    string[] tmpArr = valArr[waveIndex].Split('|');
                                    for (int j = 0; j < tmpArr.Length; j++)
                                    {
                                        if (j == 0)
                                        {
                                            continue;
                                        }
                                        string[] arr = tmpArr[j].Split(',');
                                        MonsterData md = new MonsterData
                                        {
                                            ID = int.Parse(arr[0]),
                                            mWave = waveIndex,
                                            mIndex = j,
                                            mCfg = GetMonsterCfg(int.Parse(arr[0])),
                                            mBornPos = new Vector3(float.Parse(arr[1]), float.Parse(arr[2]), float.Parse(arr[3])),
                                            mBornRote = new Vector3(0, float.Parse(arr[4]), 0),
                                            mLevel = int.Parse(arr[5])
                                        };
                                        mc.monsterLst.Add(md);
                                    }
                                }
                            }
                            break;
                        case "coin":
                            mc.coin = int.Parse(e.InnerText);
                            break;
                        case "exp":
                            mc.exp = int.Parse(e.InnerText);
                            break;
                        case "crystal":
                            mc.crystal = int.Parse(e.InnerText);
                            break;
                    }
                }
                mapCfgDataDic.Add(ID, mc);
            }
        }
    }
    //获取地图配置信息
    public MapCfg GetMapCfgData(int id)
    {
        MapCfg data;
        if (mapCfgDataDic.TryGetValue(id, out data))
        {
            return data;
        }
        return null;
    }


    private Dictionary<int, AutoGuideCfg> Dic_AutoGuide = new Dictionary<int, AutoGuideCfg>();
    private void InitAutoGuideCfg(string path)
    {
        TextAsset xml = Resources.Load<TextAsset>(path);
        if (!xml)
        {
            PECommon.Log("xml file:" + path + " not exist", PEProtocal.LogType.Error);
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);
            XmlNodeList nodList = doc.SelectSingleNode("root").ChildNodes;
            for (int i = 0; i < nodList.Count; i++)
            {
                XmlElement xmlElement = nodList[i] as XmlElement;
                if (xmlElement.GetAttributeNode("ID") == null)
                {
                    continue;
                }

                int id = Convert.ToInt32(xmlElement.GetAttributeNode("ID").InnerText);
                AutoGuideCfg cfg = new AutoGuideCfg
                {
                    ID = id
                };
                foreach (XmlElement e in nodList[i].ChildNodes)
                {
                    switch (e.Name)
                    {
                        case "npcID":
                            cfg.npcID = int.Parse(e.InnerText);
                            break;
                        case "dilogArr":
                            cfg.dialogArr = e.InnerText;
                            break;
                        case "actID":
                            cfg.actID = int.Parse(e.InnerText);
                            break;
                        case "coin":
                            cfg.coin = int.Parse(e.InnerText);
                            break;
                        case "exp":
                            cfg.exp = int.Parse(e.InnerText);
                            break;
                    }

                }
                Dic_AutoGuide.Add(id, cfg);
            }
        }
    }


    public AutoGuideCfg GetAutoGuideCfg(int id)
    {
        AutoGuideCfg cfg = null;
        if (Dic_AutoGuide.TryGetValue(id, out cfg))
        {
            return cfg;
        }
        return null;
    }

    private Dictionary<int, Dictionary<int, StrongCfg>> Dic_StrongCfg = new Dictionary<int, Dictionary<int, StrongCfg>>();
    private void InitStrongCfg(string path)
    {
        TextAsset xml = Resources.Load<TextAsset>(path);
        if (!xml)
        {
            PECommon.Log("xml file:" + path + " not exist", PEProtocal.LogType.Error);
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);
            XmlNodeList NodList = doc.SelectSingleNode("root").ChildNodes;
            for (int i = 0; i < NodList.Count; i++)
            {
                XmlElement xmlElement = NodList[i] as XmlElement;
                if (xmlElement.GetAttributeNode("ID") == null)
                {
                    continue;
                }
                int ID = Convert.ToInt32(xmlElement.GetAttributeNode("ID").InnerText);
                StrongCfg strongCfg = new StrongCfg
                {
                    ID = ID
                };
                foreach (XmlElement e in NodList[i].ChildNodes)
                {
                    int value = Int32.Parse(e.InnerText);
                    switch (e.Name)
                    {
                        case "pos":
                            strongCfg.pos = value;
                            break;
                        case "starlv":
                            strongCfg.starlv = value;
                            break;
                        case "addhp":
                            strongCfg.addhp = value;
                            break;
                        case "addhurt":
                            strongCfg.addhurt = value;
                            break;
                        case "adddef":
                            strongCfg.adddef = value;
                            break;
                        case "minlv":
                            strongCfg.minlv = value;
                            break;
                        case "coin":
                            strongCfg.coin = value;
                            break;
                        case "crystal":
                            strongCfg.crystal = value;
                            break;
                    }

                }
                Dictionary<int, StrongCfg> dic = null;
                if (Dic_StrongCfg.TryGetValue(strongCfg.pos, out dic))
                {
                    dic.Add(strongCfg.starlv, strongCfg);
                }
                else
                {
                    dic = new Dictionary<int, StrongCfg>();
                    dic.Add(strongCfg.starlv, strongCfg);
                    Dic_StrongCfg.Add(strongCfg.pos, dic);
                }
            }
        }

    }

    public StrongCfg GetStrongCfg(int pos, int starlv)
    {
        StrongCfg cfg = null;
        Dictionary<int, StrongCfg> dic = null;
        if (Dic_StrongCfg.TryGetValue(pos, out dic))
        {
            if (dic.ContainsKey(starlv))
            {
                cfg = dic[starlv];
            }
        }
        return cfg;
    }

    public int GetStrongAddPreLevel(int pos, int level, int type)
    {
        int value = 0;
        Dictionary<int, StrongCfg> dic = null;
        if (Dic_StrongCfg.TryGetValue(pos, out dic))
        {

            for (int i = 0; i < level; i++)
            {
                StrongCfg cfg;
                if (dic.TryGetValue(i, out cfg))
                {
                    switch (type)
                    {
                        case 1:
                            value += cfg.addhp;
                            break;
                        case 2:
                            value += cfg.addhurt;
                            break;
                        case 3:
                            value += cfg.adddef;
                            break;
                    }
                }

            }
        }
        return value;
    }

    private Dictionary<int, TaskRewardCfg> Dic_TaskRewardCfg = new Dictionary<int, TaskRewardCfg>();
    private void InitTaskRewardCfg(string path)
    {
        TextAsset xml = Resources.Load<TextAsset>(path);
        if (!xml)
        {
            PECommon.Log("xml file:" + path + " not exist", PEProtocal.LogType.Error);
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);
            XmlNodeList xmlNodeList = doc.SelectSingleNode("root").ChildNodes;
            for (int i = 0; i < xmlNodeList.Count; i++)
            {
                XmlElement xmlElement = xmlNodeList[i] as XmlElement;
                if (xmlElement.GetAttributeNode("ID") == null)
                {
                    continue;
                }
                int id = Convert.ToInt32(xmlElement.GetAttributeNode("ID").InnerText);
                TaskRewardCfg taskRewardCfg = new TaskRewardCfg
                {
                    ID = id
                };
                foreach (XmlElement item in xmlNodeList[i].ChildNodes)
                {
                    string value = item.InnerText;
                    switch (item.Name)
                    {
                        case "taskName":
                            taskRewardCfg.name = value;
                            break;
                        case "count":
                            taskRewardCfg.count = int.Parse(value);
                            break;
                        case "exp":
                            taskRewardCfg.exp = int.Parse(value);
                            break;
                        case "coin":
                            taskRewardCfg.coin = int.Parse(value);
                            break;
                    }
                }
                Dic_TaskRewardCfg.Add(id, taskRewardCfg);
            }
        }
    }
    public TaskRewardCfg GetTaskRewardCfg(int id)
    {
        TaskRewardCfg taskRewardCfg = null;
        if (Dic_TaskRewardCfg.TryGetValue(id, out taskRewardCfg))
        {
            return taskRewardCfg;
        }
        return null;
    }


    private Dictionary<int, SkillCfg> Dic_SkillCfg = new Dictionary<int, SkillCfg>();
    private void InitSkillCfg(string path)
    {
        TextAsset xml = Resources.Load<TextAsset>(path);
        if (!xml)
        {
            PECommon.Log("xml file:" + path + " not exist", PEProtocal.LogType.Error);
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);
            XmlNodeList xmlNodeList = doc.SelectSingleNode("root").ChildNodes;
            for (int i = 0; i < xmlNodeList.Count; i++)
            {
                XmlElement xmlElement = xmlNodeList[i] as XmlElement;
                if (xmlElement.GetAttributeNode("ID") == null)
                {
                    continue;
                }
                SkillCfg skillCfg = new SkillCfg
                {
                    ID = Convert.ToInt32(xmlElement.GetAttributeNode("ID").InnerText),
                    skillMoveLst = new List<int>(),
                    skillActionLst = new List<int>(),
                    skillDamageLst = new List<int>(),
                };
                foreach (XmlElement e in xmlElement)
                {
                    switch (e.Name)
                    {
                        case "skillName":
                            skillCfg.skillName = e.InnerText;
                            break;
                        case "cdTime":
                            skillCfg.cdTime = int.Parse(e.InnerText);
                            break;
                        case "skillTime":
                            skillCfg.skillTime = int.Parse(e.InnerText);
                            break;
                        case "aniAction":
                            skillCfg.aniAction = int.Parse(e.InnerText);
                            break;
                        case "fx":
                            skillCfg.fx = e.InnerText;
                            break;
                        case "isCombo":
                            skillCfg.isCombo = e.InnerText.Equals("1");
                            break;
                        case "isCollide":
                            skillCfg.isCollide = e.InnerText.Equals("1");
                            break;
                        case "isBreak":
                            skillCfg.isBreak = e.InnerText.Equals("1");
                            break;
                        case "dmgType":
                            if (e.InnerText.Equals("1"))
                            {
                                skillCfg.dmgType = DamageType.AD;
                            }
                            else if (e.InnerText.Equals("2"))
                            {
                                skillCfg.dmgType = DamageType.AP;
                            }
                            else
                            {
                                PECommon.Log("dmgType ERROR");
                            }
                            break;
                        case "skillMoveLst":
                            string[] valArr = e.InnerText.Split('|');
                            for (int j = 0; j < valArr.Length; j++)
                            {
                                if (valArr[j] != "")
                                {
                                    skillCfg.skillMoveLst.Add(int.Parse(valArr[j]));
                                }
                            }
                            break;
                        case "skillActionLst":
                            string[] skActionArr = e.InnerText.Split('|');
                            for (int j = 0; j < skActionArr.Length; j++)
                            {
                                if (skActionArr[j] != "")
                                {
                                    skillCfg.skillActionLst.Add(int.Parse(skActionArr[j]));
                                }
                            }
                            break;
                        case "skillDamageLst":
                            string[] skDamageArr = e.InnerText.Split('|');
                            for (int j = 0; j < skDamageArr.Length; j++)
                            {
                                if (skDamageArr[j] != "")
                                {
                                    skillCfg.skillDamageLst.Add(int.Parse(skDamageArr[j]));
                                }
                            }
                            break;
                    }
                }
                Dic_SkillCfg.Add(skillCfg.ID, skillCfg);
            }
        }
    }

    public SkillCfg GetSkillCfg(int id)
    {
        SkillCfg skillCfg = null;
        if (Dic_SkillCfg.TryGetValue(id, out skillCfg))
        {
            return skillCfg;
        }
        return null;
    }

    private Dictionary<int, SkillMoveCfg> Dic_SkillMoveCfg = new Dictionary<int, SkillMoveCfg>();
    private void InitSkillMoveCfg(string path)
    {
        TextAsset xml = Resources.Load<TextAsset>(path);
        if (!xml)
        {
            PECommon.Log("xml file:" + path + " not exist", PEProtocal.LogType.Error);
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);

            XmlNodeList nodLst = doc.SelectSingleNode("root").ChildNodes;

            for (int i = 0; i < nodLst.Count; i++)
            {
                XmlElement ele = nodLst[i] as XmlElement;

                if (ele.GetAttributeNode("ID") == null)
                {
                    continue;
                }
                int ID = Convert.ToInt32(ele.GetAttributeNode("ID").InnerText);
                SkillMoveCfg smc = new SkillMoveCfg
                {
                    ID = ID
                };

                foreach (XmlElement e in nodLst[i].ChildNodes)
                {
                    switch (e.Name)
                    {
                        case "delayTime":
                            smc.delayTime = int.Parse(e.InnerText);
                            break;
                        case "moveTime":
                            smc.moveTime = int.Parse(e.InnerText);
                            break;
                        case "moveDis":
                            smc.moveDis = float.Parse(e.InnerText);
                            break;
                    }
                }
                Dic_SkillMoveCfg.Add(ID, smc);
            }
        }
    }
    public SkillMoveCfg GetSkillMoveCfg(int id)
    {
        SkillMoveCfg smc = null;
        if (Dic_SkillMoveCfg.TryGetValue(id, out smc))
        {
            return smc;
        }
        return null;
    }

    private Dictionary<int, SkillActionCfg> Dic_SkillActionCfg = new Dictionary<int, SkillActionCfg>();
    private void InitSkillActionCfg(string path)
    {
        TextAsset xml = Resources.Load<TextAsset>(path);
        if (!xml)
        {
            PECommon.Log("xml file:" + path + " not exist", PEProtocal.LogType.Error);
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);

            XmlNodeList nodLst = doc.SelectSingleNode("root").ChildNodes;

            for (int i = 0; i < nodLst.Count; i++)
            {
                XmlElement ele = nodLst[i] as XmlElement;

                if (ele.GetAttributeNode("ID") == null)
                {
                    continue;
                }
                int ID = Convert.ToInt32(ele.GetAttributeNode("ID").InnerText);
                SkillActionCfg sac = new SkillActionCfg
                {
                    ID = ID
                };

                foreach (XmlElement e in nodLst[i].ChildNodes)
                {
                    switch (e.Name)
                    {
                        case "delayTime":
                            sac.delayTime = int.Parse(e.InnerText);
                            break;
                        case "radius":
                            sac.radius = float.Parse(e.InnerText);
                            break;
                        case "angle":
                            sac.angle = int.Parse(e.InnerText);
                            break;
                    }
                }
                Dic_SkillActionCfg.Add(ID, sac);
            }
        }
    }
    public SkillActionCfg GetSkillActionCfg(int id)
    {
        SkillActionCfg sac = null;
        if (Dic_SkillActionCfg.TryGetValue(id, out sac))
        {
            return sac;
        }
        return null;
    }

    private Dictionary<int, MonsterCfg> Dic_MonsterCfg = new Dictionary<int, MonsterCfg>();
    private void InitMonsterCfg(string path)
    {
        TextAsset xml = Resources.Load<TextAsset>(path);
        if (!xml)
        {
            PECommon.Log("xml file:" + path + " not exist", PEProtocal.LogType.Error);
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml.text);
            XmlNodeList xmlNodeList = doc.SelectSingleNode("root").ChildNodes;
            for (int i = 0; i < xmlNodeList.Count; i++)
            {
                XmlElement xmlElement = xmlNodeList[i] as XmlElement;
                if (xmlElement.GetAttributeNode("ID") == null)
                {
                    continue;
                }
                int id = Convert.ToInt32(xmlElement.GetAttributeNode("ID").InnerText);
                MonsterCfg mc = new MonsterCfg
                {
                    ID = id,
                    bps = new BattleProps()
                };
                foreach (XmlElement e in xmlNodeList[i].ChildNodes)
                {
                    switch (e.Name)
                    {
                        case "mName":
                            mc.mName = e.InnerText;
                            break;
                        case "mType":
                            if (e.InnerText.Equals("1"))
                            {
                                mc.mType = MonsterType.Normal;
                            }
                            else if (e.InnerText.Equals("2"))
                            {
                                mc.mType = MonsterType.Boss;
                            }
                            break;
                        case "isStop":
                            mc.isStop = int.Parse(e.InnerText) == 1;
                            break;
                        case "resPath":
                            mc.resPath = e.InnerText;
                            break;
                        case "skillID":
                            mc.skillID = int.Parse(e.InnerText);
                            break;
                        case "atkDis":
                            mc.atkDis = float.Parse(e.InnerText);
                            break;
                        case "hp":
                            mc.bps.hp = int.Parse(e.InnerText);
                            break;
                        case "ad":
                            mc.bps.ad = int.Parse(e.InnerText);
                            break;
                        case "ap":
                            mc.bps.ap = int.Parse(e.InnerText);
                            break;
                        case "addef":
                            mc.bps.addef = int.Parse(e.InnerText);
                            break;
                        case "apdef":
                            mc.bps.apdef = int.Parse(e.InnerText);
                            break;
                        case "dodge":
                            mc.bps.dodge = int.Parse(e.InnerText);
                            break;
                        case "pierce":
                            mc.bps.pierce = int.Parse(e.InnerText);
                            break;
                        case "critical":
                            mc.bps.critical = int.Parse(e.InnerText);
                            break;
                    }
                }
                Dic_MonsterCfg.Add(id, mc);
            }
        }
    }
    public MonsterCfg GetMonsterCfg(int id)
    {
        MonsterCfg monsterCfg = null;
        if (Dic_MonsterCfg.TryGetValue(id, out monsterCfg))
        {
            return monsterCfg;
        }
        return null;
    }


    public void ResetSkillCfgs()
    {
        Dic_SkillCfg.Clear();
        InitSkillCfg(PathDefine.SkillCfg);
        Dic_SkillMoveCfg.Clear();
        InitSkillMoveCfg(PathDefine.SkillMoveCfg);
        PECommon.Log("Reset SkillCfgs...");
        Dic_SkillActionCfg.Clear();
        InitSkillActionCfg(PathDefine.SkillActionCfg);
    }
}
