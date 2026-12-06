using PEProtocal;
using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;


public class EntityBase
{
    public AniState currentAniState = AniState.None;

    public BattleMgr battleMgr = null;
    public SkillMgr skillMgr = null;
    public StateMgr stateMgr = null;
    protected Controller controller = null;

    public bool canControl = true;
    public bool canRlsSkill = true;

    public EntityType entityType = EntityType.None;

    public EntityState entityState = EntityState.None;

    public Queue<int> Que_Combo = new Queue<int>();
    public SkillCfg curSkillCfg;
    public int nextSkillID = 0;

    private string name;
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }

    private BattleProps props;
    public BattleProps Props
    {
        get
        {
            return props;
        }

        protected set
        {
            props = value;
        }
    }

    private int hp;
    public int HP
    {
        get
        {
            return hp;
        }

        set
        {
            //通知UI层TODO
            //PECommon.Log("hp change:" + hp + " to " + value);
            SetHpPrg(hp, value);
            hp = value;
        }
    }

    //技能位移的回调ID
    public List<int> skMoveCBLst = new List<int>();
    //技能伤害计算回调ID
    public List<int> skActionCBLst = new List<int>();

    public int skEndCB = -1;


    public void Move()
    {
        stateMgr.ChangeStatus(this, AniState.Move, null);
    }

    public void Idle()
    {
        stateMgr.ChangeStatus(this, AniState.Idle, null);
    }
    public void Attack(int skillID)
    {
        stateMgr.ChangeStatus(this, AniState.Attack, skillID);
    }
    public void Born()
    {
        stateMgr.ChangeStatus(this, AniState.Born, null);
    }
    public void Hit()
    {
        stateMgr.ChangeStatus(this, AniState.Hit, null);
    }
    public void Die()
    {
        stateMgr.ChangeStatus(this, AniState.Die, null);
    }



    public virtual void TickAILogic() { }

    public void SetCtrl(Controller ctrl)
    {
        controller = ctrl;
    }
    public void SetActive(bool active = true)
    {
        if (controller != null)
        {
            controller.gameObject.SetActive(active);
        }
    }
    public void SetBlend(float blend)
    {
        if (controller != null)
        {
            controller.SetBlend(blend);
        }
    }

    public void SetDir(Vector2 dir)
    {
        if (controller != null)
        {
            controller.Dir = dir;
        }
    }

    public void SetAction(int act)
    {
        if (controller != null)
        {
            controller.SetAction(act);
        }
    }

    public virtual void SetFX(string name, float destroy)
    {
        if (controller != null)
        {
            controller.SetFX(name, destroy);
        }
    }
    public virtual void SetSkillMoveState(bool move, float speed = 0f)
    {
        if (controller != null)
        {
            controller.SetSkillMoveState(move, speed);
        }
    }

    public virtual void SkillAttack(int skillID)
    {
        skillMgr.SkillAttack(this, skillID);
    }

    public virtual Vector3 GetPos()
    {
        return controller.transform.position;
    }

    public virtual Transform GetTrans()
    {
        return controller.transform;
    }
    public AnimationClip[] GetAniClips()
    {
        if (controller != null)
        {
            return controller.animator.runtimeAnimatorController.animationClips;
        }
        return null;
    }

    public virtual Vector2 GetDirInput()
    {
        return Vector2.zero;
    }

    public virtual void SetBattleProps(BattleProps props)
    {
        HP = props.hp;
        Props = props;
    }
    public virtual void SetDodge()
    {
        if (controller != null)
        {
            GameRoot.Instance.dynamicWnd.SetDodge(Name);
        }
    }
    public virtual void SetCritical(int critical)
    {
        if (controller != null)
        {
            GameRoot.Instance.dynamicWnd.SetCritical(Name, critical);
        }
    }
    public virtual void SetHurt(int hurt)
    {
        if (controller != null)
        {
            GameRoot.Instance.dynamicWnd.SetHurt(Name, hurt);
        }
    }
    public virtual void SetHpPrg(int oldval, int newval)
    {
        if (controller != null)
        {
            GameRoot.Instance.dynamicWnd.SetHpPrg(Name, oldval, newval);
        }
    }

    public virtual Vector2 CalcTargetDir()
    {
        return Vector2.zero;
    }

    public void ExitCurAttack()
    {
        canControl = true;

        if (curSkillCfg != null)
        {
            if (!curSkillCfg.isBreak)
            {
                entityState = EntityState.None;
            }

            if (curSkillCfg.isCombo)
            {
                if (Que_Combo.Count > 0)
                {
                    nextSkillID = Que_Combo.Dequeue();
                }
                else
                {
                    nextSkillID = 0;
                }
            }
            curSkillCfg = null;
        }
        SetAction(Constants.ActionDefault);
    }

    public virtual void SetAtkRotation(Vector2 dir, bool offset = false)
    {
        if (controller != null)
        {
            if (offset)
            {
                controller.SetAtkRotationCam(dir);
            }
            else
            {
                controller.SetAtkRotationLocal(dir);
            }
        }
    }

    public virtual bool GetBreakState()
    {
        return true;
    }

    public AudioSource GetAudio()
    {
        return controller.GetComponent<AudioSource>();
    }
    public CharacterController GetCC()
    {
        return controller.GetComponent<CharacterController>();
    }

    public void RmvActionCB(int tid)
    {
        int index = -1;
        for (int i = 0; i < skActionCBLst.Count; i++)
        {
            if (skActionCBLst[i] == tid)
            {
                index = i;
                break;
            }
        }
        if (index != -1)
        {
            skActionCBLst.RemoveAt(index);
        }
    }

    public void RmvMoveCB(int tid)
    {
        int index = -1;
        for (int i = 0; i < skMoveCBLst.Count; i++)
        {
            if (skMoveCBLst[i] == tid)
            {
                index = i;
                break;
            }
        }
        if (index != -1)
        {
            skMoveCBLst.RemoveAt(index);
        }
    }
    public void RmvSkillCB()
    {
        SetDir(Vector2.zero);
        SetSkillMoveState(false);

        for (int i = 0; i < skMoveCBLst.Count; i++)
        {
            int tid = skMoveCBLst[i];
            TimerSvc.Instance.DelTask(tid);
        }

        for (int i = 0; i < skActionCBLst.Count; i++)
        {
            int tid = skActionCBLst[i];
            TimerSvc.Instance.DelTask(tid);
        }

        //攻击被中断，删除定时回调
        if (skEndCB != -1)
        {
            TimerSvc.Instance.DelTask(skEndCB);
            skEndCB = -1;
        }
        skMoveCBLst.Clear();
        skActionCBLst.Clear();


        //清空连招
        if (nextSkillID != 0 || Que_Combo.Count > 0)
        {
            nextSkillID = 0;
            Que_Combo.Clear();

            battleMgr.lastTime = 0;
            battleMgr.curNormalAttackIndex = 0;
        }
    }
}
