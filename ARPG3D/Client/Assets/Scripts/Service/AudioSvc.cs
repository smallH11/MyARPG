using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSvc : MonoBehaviour
{
    //单例模式
    private static AudioSvc instance = null;
    public static AudioSvc Instance => instance;


    public AudioSource Audio_BG;
    public AudioSource Audio_UI;    

    public void InitSvc()
    {
        instance = this;
    }

    //播放背景音乐
    public void PlayBGMusic(string name, bool isLoop = true)
    {
        AudioClip audioClip = ResSvc.Instance.LoadAudio("ResAudio/" + name, true);
        if(Audio_BG.clip == null || Audio_BG.clip.name != audioClip.name)
        {
            Audio_BG.clip = audioClip;
            Audio_BG.loop = isLoop;
            Audio_BG.Play();
        }
    }

    //播放UI音效
    public void PlayUIMusic(string name)
    {
        AudioClip audioClip = ResSvc.Instance.LoadAudio("ResAudio/" + name, true);
        Audio_UI.clip = audioClip;
        Audio_UI.Play();
    }
    public void PlayCharAudio(string name, AudioSource audioSrc)
    {
        AudioClip audio = ResSvc.Instance.LoadAudio("ResAudio/" + name, true);
        audioSrc.clip = audio;
        audioSrc.Play();
    }

    public void StopBGMusic()
    {
        if(Audio_BG != null)
        {
            Audio_BG.Stop();
        }
    }
}
