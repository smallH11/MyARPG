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

    protected float verticalSpeed;

    // 所有状态统一使用带碰撞检测的移动方式，包括待机和技能位移。
    protected void MoveCharacter(Vector3 horizontalVelocity)
    {
        if (characterController == null || !characterController.enabled)
        {
            // 主城寻路会暂时接管移动，并禁用胶囊体控制器。
            verticalSpeed = 0f;
            return;
        }

        if (characterController.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;
        else
            verticalSpeed += Physics.gravity.y * Time.deltaTime;

        horizontalVelocity.y = verticalSpeed;
        CollisionFlags collisions = characterController.Move(horizontalVelocity * Time.deltaTime);
        if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;
    }

    public virtual void Init()
    {
        timerSvc = TimerSvc.Instance;
        // 生成逻辑会在初始化前设置变换。关闭物理自动同步时，需在首次移动前
        // 将该位置和朝向同步至底层胶囊体控制器。
        Physics.SyncTransforms();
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

