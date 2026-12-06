using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WindowRoot : MonoBehaviour
{
    protected NetSvc netSvc = null;
    protected ResSvc resSvc = null;
    protected AudioSvc audioSvc = null;
    protected TimerSvc timerSvc = null;
    public void SetWndState(bool isActive = true)
    {
        if(gameObject.activeSelf != isActive)
        {
            gameObject.SetActive(isActive);
        }
        if(isActive)
        {
            InitWnd();
        }
        else
        {
            ClearWnd();
        }
        if (PlayerInputController.Instance != null)
            PlayerInputController.Instance.RefreshControlState();
    }
    public bool GetWndState()
    {
        return gameObject.activeSelf;
    }

    protected virtual void InitWnd()
    {
        netSvc = NetSvc.Instance;
        resSvc = ResSvc.Instance;
        audioSvc = AudioSvc.Instance;
        timerSvc = TimerSvc.Instance;
    }
    protected virtual void ClearWnd()
    {
        netSvc = null;
        resSvc = null;
        audioSvc = null;
        timerSvc = null;
    }
    #region 控制界面的显隐
    protected virtual void SetActive(GameObject obj,bool isActive = true)
    {
        obj.SetActive(isActive);
    }
    protected virtual void SetActive(Transform trans,bool isActive = true)
    {
        trans.gameObject.SetActive(isActive);
    }
    protected virtual void SetActive(RectTransform rectTrans, bool isActive = true)
    {
        rectTrans.gameObject.SetActive(isActive);
    }
    protected virtual void SetActive(Image img, bool isActive = true)
    {
        img.gameObject.SetActive(isActive);
    }
    protected virtual void SetActive(Text txt, bool isActive = true)
    {
        txt.gameObject.SetActive(isActive);
    }
    #endregion

    #region 设置文字组件的内容
    protected virtual void SetText(Text txt,string content = "")
    {
        txt.text = content;
    }
    protected virtual void SetText(Text txt,int num = 0)
    {
        SetText(txt, num.ToString());
    }
    protected virtual void SetText(Transform trans, string content = "")
    {
        SetText(trans.GetComponent<Text>(), content);
    }
    protected virtual void SetText(Transform trans, int num = 0)
    {
        SetText(trans.GetComponent<Text>(), num);
    }
    #endregion
    public void SetSprite(Image img, string path)
    {
        Sprite sprite = resSvc.LoadSprite(path, true);
        img.sprite = sprite;
    }

    public Transform GetTrans(Transform trans, string name)
    {
        if(trans != null)
        {
            return trans.Find(name);
        }
        else
        {
            return transform.Find(name);
        }
    }

    protected T GetOrAddComponect<T>(GameObject obj)where T: Component
    {
        T t = obj.GetComponent<T>();
        if(t == null)
        {
            t = obj.AddComponent<T>();
        }
        return t;
    }

    protected void OnClickDown(GameObject obj, Action<PointerEventData> action)
    {
        PEListener listener = GetOrAddComponect<PEListener>(obj);
        listener.onClickDown = action;
    }
    protected void OnClickUp(GameObject obj, Action<PointerEventData> action)
    {
        PEListener listener = GetOrAddComponect<PEListener>(obj);
        listener.onClickUp = action;
    }
    protected void OnDrag(GameObject obj, Action<PointerEventData> action)
    {
        PEListener listener = GetOrAddComponect<PEListener>(obj);
        listener.onDrag = action;
    }
    protected void OnClick(GameObject obj, Action<object> action,object i)
    {
        PEListener listener = GetOrAddComponect<PEListener>(obj);
        listener.onClick = action;
        listener.obj = i;
    }
}
