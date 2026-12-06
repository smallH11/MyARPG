using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : Controller
{
    public GameObject FX_DaggerSkill1;
    public GameObject FX_DaggerSkill2;
    public GameObject FX_DaggerSkill3;
    public GameObject FX_DaggerNormal1;
    public GameObject FX_DaggerNormal2;
    public GameObject FX_DaggerNormal3;
    public GameObject FX_DaggerNormal4;
    public GameObject FX_DaggerNormal5;

    [SerializeField, Min(0.01f)]
    private float rotationSmoothTime = 0.12f;

    private float rotationVelocity;
    private Vector3 moveDirection;
    private float currentBlend;
    private float targetBlend;

    [SerializeField, Min(0.1f)] private float jumpHeight = 1f;
    private const float JumpAnticipation = 0.25f;
    private const float JumpDuration = 1.67f;
    private float jumpElapsed;
    private bool jumpPending;
    private bool hasJumpAnimation;
    private bool hasActionParameter;
    private float lastGroundedTime = float.NegativeInfinity;
    public bool IsJumping { get; private set; }

    public bool TryJump()
    {
        if (!hasJumpAnimation || IsJumping || !isActiveAndEnabled
            || characterController == null || !characterController.enabled
            || (!characterController.isGrounded && Time.time - lastGroundedTime > 0.1f) || skillMove
            || (hasActionParameter && animator.GetInteger("Action") != Constants.ActionDefault)
            || animator.IsInTransition(0)) return false;

        IsJumping = true;
        jumpPending = true;
        jumpElapsed = 0f;
        animator.SetBool("Grounded", false);
        animator.ResetTrigger("Jump");
        animator.SetTrigger("Jump");
        return true;
    }

    public override void Init()
    {
        base.Init();

        hasJumpAnimation = false;
        hasActionParameter = false;
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == "Jump") hasJumpAnimation = true;
            if (parameter.name == "Action") hasActionParameter = true;
        }
        IsJumping = false;
        jumpPending = false;
        verticalSpeed = 0f;

        InitCam();

        if(FX_DaggerSkill1 != null)
        {
            Dic_FX.Add(FX_DaggerSkill1.name, FX_DaggerSkill1);
        }
        if (FX_DaggerSkill2 != null)
        {
            Dic_FX.Add(FX_DaggerSkill2.name, FX_DaggerSkill2);
        }
        if (FX_DaggerSkill3 != null)
        {
            Dic_FX.Add(FX_DaggerSkill3.name, FX_DaggerSkill3);
        }
        if (FX_DaggerNormal1 != null)
        {
            Dic_FX.Add(FX_DaggerNormal1.name, FX_DaggerNormal1);
        }
        if (FX_DaggerNormal2 != null)
        {
            Dic_FX.Add(FX_DaggerNormal2.name, FX_DaggerNormal2);
        }
        if (FX_DaggerNormal3 != null)
        {
            Dic_FX.Add(FX_DaggerNormal3.name, FX_DaggerNormal3);
        }
        if (FX_DaggerNormal4 != null)
        {
            Dic_FX.Add(FX_DaggerNormal4.name, FX_DaggerNormal4);
        }
        if (FX_DaggerNormal5 != null)
        {
            Dic_FX.Add(FX_DaggerNormal5.name, FX_DaggerNormal5);
        }

    }

    private bool InitCam()
    {
        if(Trans_Cam == null)
        {
            if(Camera.main == null)
            {
                return false;
            }
            Trans_Cam = Camera.main.transform;
        }
        return true;
    }

    private void Update()
    {
        if (IsJumping)
        {
            jumpElapsed += Time.deltaTime;
            // 受击、死亡等业务状态可打断预备动作，但不能在空中清除重力。
            if (hasActionParameter && animator.GetInteger("Action") != Constants.ActionDefault)
            {
                jumpPending = false;
                IsJumping = false;
                animator.ResetTrigger("Jump");
            }
            else if (jumpPending && jumpElapsed >= JumpAnticipation)
            {
                jumpPending = false;
                if (characterController != null && characterController.enabled
                    && isActiveAndEnabled)
                    verticalSpeed = Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * jumpHeight);
            }
        }
        if (currentBlend != targetBlend)
        {
            UpdateMixBlend();
        }

        Vector3 velocity = Vector3.zero;
        if(isMove)
        {
            SetDir();
            velocity = moveDirection * Constants.PlayerMoveSpeed;
        }
        else
        {
            // 不要将移动时的转向惯性带入攻击或下一次移动。
            rotationVelocity = 0;
        }

        if (skillMove)
        {
            velocity += transform.forward * skillMoveSpeed;
        }
        MoveCharacter(velocity);
        if (hasJumpAnimation)
        {
            bool grounded = characterController != null && characterController.enabled
                && characterController.isGrounded && verticalSpeed <= 0f && !jumpPending;
            animator.SetBool("Grounded", grounded);
            if (grounded) lastGroundedTime = Time.time;
            if (IsJumping && grounded && jumpElapsed >= JumpDuration)
                IsJumping = false;
        }
    }
    private void SetDir()
    {
        if(!InitCam())
        {
            moveDirection = Vector3.zero;
            return;
        }
        float angle = Vector2.SignedAngle(Dir, new Vector2(0, 1)) + Trans_Cam.eulerAngles.y;
        float smoothedAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, angle,
            ref rotationVelocity, rotationSmoothTime);
        transform.rotation = Quaternion.Euler(0, smoothedAngle, 0);
        // 角色逐渐转向输入方向时，仍需保持输入响应及时。
        moveDirection = Quaternion.Euler(0, angle, 0) * Vector3.forward;
    }
    public override void SetBlend(float blend)
    {
        targetBlend = blend;
    }
    private void UpdateMixBlend()
    {
        if(Mathf.Abs(currentBlend - targetBlend) < Constants.AccelerSpeed * Time.deltaTime)
        {
            currentBlend = targetBlend;
        }
        else if(currentBlend > targetBlend)
        {
            currentBlend -= Constants.AccelerSpeed * Time.deltaTime;
        }
        else
        {
            currentBlend += Constants.AccelerSpeed * Time.deltaTime;
        }
        animator.SetFloat("Blend", currentBlend);
    }

    public override void SetFX(string name, float destroy)
    {
        GameObject obj;
        if (Dic_FX.TryGetValue(name, out obj))
        {
            obj.SetActive(true);
            timerSvc.AddTimeTask((int tid) =>
            {
                obj.SetActive(false);
            }, destroy);
        }
    }
}
