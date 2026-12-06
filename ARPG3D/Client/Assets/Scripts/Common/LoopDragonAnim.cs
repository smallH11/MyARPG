using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopDragonAnim : MonoBehaviour
{
    private Animation Anim_DragonFly;
    private void Awake()
    {
        Anim_DragonFly = GetComponent<Animation>();
    }
    private void Start()
    {
        if(Anim_DragonFly != null)
        {
            InvokeRepeating("PlayFlyAnim", 0, 20);
        }
    }
    private void PlayFlyAnim()
    {
        if(Anim_DragonFly != null)
        {
            Anim_DragonFly.Play();
        }
    }
}
