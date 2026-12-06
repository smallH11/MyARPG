using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DynamicWnd : WindowRoot
{
    public Animation anim;
    public Text txt;

    public Transform Trans_UIHpRoot;
    public Animation Anim_SelfDodge;

    private Dictionary<string, ItemEntityHP> Dic_ItemEntityHps = new Dictionary<string, ItemEntityHP>();

    //提示消息队列
    private Queue<string> Que_Tips = new Queue<string>();
    private bool isShowTips = true;

    protected override void InitWnd()
    {
        base.InitWnd();

        SetActive(txt, false);
    }

    //用于外部调用——添加提示消息 入队列
    public void AddTips(string content)
    {
        lock (Que_Tips)
        {
            Que_Tips.Enqueue(content);
        }
    }

    private void Update()
    {
        if (Que_Tips.Count > 0 && isShowTips)
        {
            lock (Que_Tips)
            {
                isShowTips = false;
                string tips = Que_Tips.Dequeue();
                SetTips(tips);
            }

        }
    }

    //显示提示消息并播放动画
    private void SetTips(string content)
    {
        SetActive(txt, true);
        SetText(txt, content);

        AnimationClip clip = anim.GetClip("Text_TipsAnim");
        anim.Play();

        StartCoroutine(AniPlayDone(clip.length, () =>
        {
            SetActive(txt, false);
            isShowTips = true;
        }));
    }
    private IEnumerator AniPlayDone(float time, Action action)
    {
        yield return new WaitForSeconds(time);
        action?.Invoke();
    }
    public void AddHpItemInfo(string mName, Transform trans, int hp)
    {
        ItemEntityHP itemEntityHP = null;
        if (Dic_ItemEntityHps.TryGetValue(mName, out itemEntityHP))
        {
            return;
        }
        else
        {
            GameObject obj = resSvc.LoadPrefab(PathDefine.HPItemPrefab, true);
            obj.transform.SetParent(Trans_UIHpRoot);
            obj.transform.localPosition = new Vector3(-1000, 0, 0);
            ItemEntityHP ieh = obj.GetComponent<ItemEntityHP>();
            ieh.InitItemInfo(trans, hp);
            Dic_ItemEntityHps.Add(mName, ieh);
        }
    }
    public void RemoveHpItemInfo(string mName)
    {
        ItemEntityHP itemEntityHP = null;
        if (Dic_ItemEntityHps.TryGetValue(mName, out itemEntityHP))
        {
            Destroy(itemEntityHP.gameObject);
            Dic_ItemEntityHps.Remove(mName);
        }
    }
    public void RemoveAllHpItemInfo()
    {
        foreach (var item in Dic_ItemEntityHps)
        {
            Destroy(item.Value.gameObject);
        }
        Dic_ItemEntityHps.Clear();
    }
    public void SetCritical(string mName, int critical)
    {
        ItemEntityHP itemEntityHP = null;
        if (Dic_ItemEntityHps.TryGetValue(mName, out itemEntityHP))
        {
            itemEntityHP.SetCritical(critical);
        }
    }

    public void SetDodge(string mName)
    {
        ItemEntityHP itemEntityHP = null;
        if (Dic_ItemEntityHps.TryGetValue(mName, out itemEntityHP))
        {
            itemEntityHP.SetDodge();
        }
    }

    public void SetHurt(string mName, int hurt)
    {
        ItemEntityHP itemEntityHP = null;
        if (Dic_ItemEntityHps.TryGetValue(mName, out itemEntityHP))
        {
            itemEntityHP.SetHurt(hurt);
        }
    }

    public void SetHpPrg(string mName, int oldValue, int newValue)
    {
        ItemEntityHP itemEntityHP = null;
        if (Dic_ItemEntityHps.TryGetValue(mName, out itemEntityHP))
        {
            itemEntityHP.SetHpPrg(oldValue, newValue);
        }
    }

    public void SetSelfDodge()
    {
        Anim_SelfDodge.Stop();
        Anim_SelfDodge.Play();
    }
}
