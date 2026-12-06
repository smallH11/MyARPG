using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Owns keyboard/mouse state independently of the HUD and battle FSM.</summary>
[DefaultExecutionOrder(-200)]
public sealed class PlayerInputController : MonoBehaviour
{
    public static PlayerInputController Instance { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public float ZoomInput { get; private set; }
    public bool CanUseCombatInput => IsGameplayAvailable && !cursorAction.IsPressed();
    public bool CanLook => CanUseCombatInput;

    private InputActionAsset actions;
    private InputAction moveAction, lookAction, zoomAction, attackAction;
    private InputAction cursorAction, pauseAction;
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
                // These are HUDs; every other existing window is modal.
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

    // Called immediately by WindowRoot, including when UI changes later in a frame.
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
        // Escape uses the existing battle pause window; it never closes reward screens.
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

        // A click used to close a window or release Alt must not leak into gameplay.
        if (inBattle && combatEnabled && combatWasEnabled)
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
