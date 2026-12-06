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

    private Vector3 camOffset;

    private float currentBlend;
    private float targetBlend;

    public override void Init()
    {
        base.Init();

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
            camOffset = transform.position - Trans_Cam.position;
        }
        return true;
    }

    private void Update()
    {
        /*
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector2 _dir = new Vector2(h, v).normalized;
        
        if(_dir != Vector2.zero)
        {
            Dir = _dir;
            SetBlend(Constants.BlendWalk);
        }
        else
        {
            Dir = Vector2.zero;
            SetBlend(Constants.BlendIdle);
        }
        */
      

        if (currentBlend != targetBlend)
        {
            UpdateMixBlend();
        }

        if(isMove)
        {
            SetDir();
            SetMove();
            SetCam();
        }

        if (skillMove)
        {
            SetSkillMove();
            //相机跟随
            SetCam();
        }
    }
    private void SetDir()
    {
        if(!InitCam())
        {
            return;
        }
        float angle = Vector2.SignedAngle(Dir, new Vector2(0, 1)) + Trans_Cam.eulerAngles.y;
        Vector3 eulerAngles = new Vector3(0, angle, 0);
        transform.localEulerAngles = eulerAngles;
    }
    private void SetMove()
    {
        characterController.Move(transform.forward * Time.deltaTime * Constants.PlayerMoveSpeed);
        characterController.Move(Vector3.down * Time.deltaTime * Constants.MonsterMoveSpeed);
    }
    private void SetSkillMove()
    {
        characterController.Move(transform.forward * Time.deltaTime * skillMoveSpeed);
    }
    public  void SetCam()
    {
        if (Trans_Cam != null)
        {
            Trans_Cam.position = transform.position - camOffset;
        }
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
