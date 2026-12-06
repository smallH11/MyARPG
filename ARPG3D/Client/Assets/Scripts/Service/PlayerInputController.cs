using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>独立管理键盘和鼠标状态，不依赖战斗界面和战斗状态机。</summary>
[DefaultExecutionOrder(-200)]
public sealed class PlayerInputController : MonoBehaviour
{
    public static PlayerInputController Instance { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public float ZoomInput { get; private set; }
    public bool CanUseCombatInput => IsGameplayAvailable && !cursorAction.IsPressed();
    public bool CanLook => CanUseCombatInput;
    public bool CanAttack => CanUseCombatInput && player != null && !player.IsJumping;

    private InputActionAsset actions;
    private InputAction moveAction, lookAction, zoomAction, attackAction;
    private InputAction cursorAction, pauseAction, jumpAction;
    private readonly InputAction[] skills = new InputAction[3];
    private WindowRoot[] windows;
    private PlayerController player;
    private bool inBattle;
    private bool focused = true;
    private bool combatWasEnabled;
    private ThirdPersonCameraController cameraController;

    private bool IsGameplayAvailable
    {
        get
        {
            if (!focused || player == null || !player.gameObject.activeInHierarchy)
                return false;
            foreach (WindowRoot window in windows)
            {
                // 这些窗口属于常驻状态界面，其余现有窗口均为模态窗口。
                if (window != null && window.gameObject.activeInHierarchy
                    && !(window is MainCityWnd) && !(window is PlayerCtrlWnd)
                    && !(window is DynamicWnd))
                    return false;
            }
            return !inBattle || (BattleSys.Instance != null
                && BattleSys.Instance.playerCtrlWnd.gameObject.activeInHierarchy
                && BattleSys.Instance.battleMgr != null
                && !BattleSys.Instance.battleMgr.isPauseGame);
        }
    }

    private void Awake()
    {
        Instance = this;
        windows = GetComponentsInChildren<WindowRoot>(true);
        actions = Instantiate(Resources.Load<InputActionAsset>("Input/PlayerControls"));
        InputActionMap gameplay = actions.FindActionMap("Gameplay", true);
        moveAction = gameplay.FindAction("Move", true);
        lookAction = gameplay.FindAction("Look", true);
        zoomAction = gameplay.FindAction("Zoom", true);
        attackAction = gameplay.FindAction("Attack", true);
        cursorAction = gameplay.FindAction("Cursor", true);
        pauseAction = gameplay.FindAction("Pause", true);
        jumpAction = gameplay.FindAction("Jump", true);
        for (int i = 0; i < skills.Length; i++)
            skills[i] = gameplay.FindAction("Skill" + (i + 1), true);
        cameraController = gameObject.AddComponent<ThirdPersonCameraController>();
    }

    private void OnEnable()
    {
        if (actions != null) actions.Enable();
    }

    public void Bind(PlayerController target, bool battle)
    {
        PrepareForSceneChange();
        player = target;
        inBattle = battle;
        cameraController.Bind(target.transform);
        RefreshControlState();
    }

    public void PrepareForSceneChange()
    {
        StopMovement();
        player = null;
        combatWasEnabled = false;
        if (cameraController != null) cameraController.Unbind();
        SetCursor(false);
    }

    // 由 WindowRoot 立即调用，包括同一帧内稍后发生界面变化的情况。
    public void RefreshControlState()
    {
        if (!IsGameplayAvailable) StopMovement();
        if (!CanUseCombatInput)
        {
            LookInput = Vector2.zero;
            ZoomInput = 0;
            combatWasEnabled = false;
        }
        SetCursor(CanLook);
    }

    private void Update()
    {
        // 按下 Esc 键时使用现有战斗暂停窗口，不关闭奖励界面。
        if (inBattle && player != null && focused && pauseAction.WasPressedThisFrame())
        {
            BattleSys battle = BattleSys.Instance;
            if (battle.battleEndWnd.gameObject.activeInHierarchy && battle.battleEndWnd.IsPause)
                battle.battleEndWnd.OnClick_Close();
            else if (IsGameplayAvailable)
                battle.playerCtrlWnd.Click_Head();
        }

        bool gameplayEnabled = IsGameplayAvailable;
        bool combatEnabled = CanUseCombatInput;
        MoveInput = gameplayEnabled ? Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1) : Vector2.zero;
        LookInput = combatEnabled ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        ZoomInput = combatEnabled ? zoomAction.ReadValue<float>() : 0;
        SetCursor(combatEnabled);

        if (player != null)
        {
            if (inBattle)
                BattleSys.Instance.SetMoveDir(MoveInput);
            else if (MoveInput != Vector2.zero || player.Dir != Vector2.zero)
                MainCitySys.Instance.SetMoveDir(MoveInput);
        }

        if (combatEnabled && combatWasEnabled && jumpAction.WasPressedThisFrame())
        {
            if (inBattle)
            {
                EntityPlayer entity = BattleSys.Instance.battleMgr.entitySelfPlayer;
                if (entity != null && entity.canControl
                    && (entity.currentAniState == AniState.Idle || entity.currentAniState == AniState.Move))
                    player.TryJump();
            }
            else MainCitySys.Instance.TryJump();
        }

        // 用于关闭窗口或松开 Alt 键时产生的点击，不应触发游戏操作。
        if (inBattle && combatEnabled && combatWasEnabled && !player.IsJumping)
        {
            PlayerCtrlWnd hud = BattleSys.Instance.playerCtrlWnd;
            if (attackAction.WasPressedThisFrame()) hud.ClickNormalAtk();
            if (skills[0].WasPressedThisFrame()) hud.ClickSkill1Atk();
            if (skills[1].WasPressedThisFrame()) hud.ClickSkill2Atk();
            if (skills[2].WasPressedThisFrame()) hud.ClickSkill3Atk();
        }
        combatWasEnabled = combatEnabled;
    }

    private void StopMovement()
    {
        MoveInput = Vector2.zero;
        LookInput = Vector2.zero;
        ZoomInput = 0;
        if (player == null) return;
        if (inBattle && BattleSys.Instance != null && BattleSys.Instance.battleMgr != null)
            BattleSys.Instance.SetMoveDir(Vector2.zero);
        else
        {
            player.Dir = Vector2.zero;
            player.SetBlend(Constants.BlendIdle);
        }
    }

    private static void SetCursor(bool capture)
    {
        CursorLockMode mode = capture ? CursorLockMode.Locked : CursorLockMode.None;
        if (Cursor.lockState != mode) Cursor.lockState = mode;
        Cursor.visible = !capture;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        focused = hasFocus;
        combatWasEnabled = false;
        RefreshControlState();
    }

    private void OnDisable()
    {
        if (actions != null) actions.Disable();
        StopMovement();
        combatWasEnabled = false;
        SetCursor(false);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (actions != null) Destroy(actions);
    }
}
