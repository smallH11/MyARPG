using System;
using System.Collections.Generic;
using UnityEngine;


public class Controller : MonoBehaviour
{
    public Animator animator;

    public Transform Trans_HpRoot;
    public CharacterController characterController;

    protected bool isMove = false;
    private Vector2 dir = Vector2.zero;
    public Vector2 Dir
    {
        get
        {
            return dir;
        }
        set
        {
            if (value == Vector2.zero)
            {
                isMove = false;
            }
            else
            {
                isMove = true;
            }
            dir = value;
        }
    }

    protected TimerSvc timerSvc = null;
    protected Dictionary<string, GameObject> Dic_FX = new Dictionary<string, GameObject>();

    protected bool skillMove = false;
    protected float skillMoveSpeed = 0f;

    protected Transform Trans_Cam;

    public virtual void Init()
    {
        timerSvc = TimerSvc.Instance;
    }

    public virtual void SetBlend(float blend)
    {
        animator.SetFloat("Blend", blend);
    }
    public void SetAction(int act)
    {
        animator.SetInteger("Action", act); 
    }

    public virtual void SetFX(string name, float destroy)
    {
    }
    public void SetSkillMoveState(bool move, float skillSpeed = 0f)
    {
        skillMove = move;
        skillMoveSpeed = skillSpeed;
    }

    public virtual void SetAtkRotationLocal(Vector2 atkDir)
    {
        float angle = Vector2.SignedAngle(atkDir, new Vector2(0, 1));
        Vector3 eulerAngles = new Vector3(0, angle, 0);
        transform.localEulerAngles = eulerAngles;
    }

    public virtual void SetAtkRotationCam(Vector2 camDir)
    {
        float angle = Vector2.SignedAngle(camDir, new Vector2(0, 1)) + Trans_Cam.eulerAngles.y;
        Vector3 eulerAngles = new Vector3(0, angle, 0);
        transform.localEulerAngles = eulerAngles;
    }
}

