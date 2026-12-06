using Cinemachine;
using UnityEngine;

/// <summary>常驻的世界相机控制架构，在玩家每次重新生成时重新绑定。</summary>
[DefaultExecutionOrder(-100)]
public sealed class ThirdPersonCameraController : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float verticalSensitivity = 0.0015f;
    [SerializeField] private float minimumDistance = 2.5f;
    [SerializeField] private float maximumDistance = 10f;
    [SerializeField] private float distance = 6f;
    [SerializeField] private LayerMask obstacleLayers = ~(1 << 9 | 1 << 10 | 1 << 2);

    private Transform target;
    private Transform anchor;
    private CinemachineFreeLook freeLook;
    private float height;

    public void Bind(Transform followTarget)
    {
        target = followTarget;
        height = 1.25f * target.lossyScale.y;
        Camera output = Camera.main;
        if (output == null)
        {
            target = null;
            Debug.LogError("Third-person camera requires a MainCamera in the loaded scene.");
            return;
        }
        CinemachineBrain brain = output.GetComponent<CinemachineBrain>();
        if (brain == null) brain = output.gameObject.AddComponent<CinemachineBrain>();
        brain.m_UpdateMethod = CinemachineBrain.UpdateMethod.LateUpdate;
        brain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0);

        if (freeLook == null) CreateRig();
        anchor.position = target.position + Vector3.up * height;
        // 锚点独立于角色的旋转和缩放。
        anchor.rotation = Quaternion.identity;
        freeLook.Follow = anchor;
        freeLook.LookAt = anchor;
        freeLook.m_XAxis.Value = target.eulerAngles.y;
        freeLook.m_YAxis.Value = 0.55f;
        ApplyDistance();
        freeLook.gameObject.SetActive(true);
        freeLook.PreviousStateIsValid = false;
    }

    private void CreateRig()
    {
        anchor = new GameObject("PlayerCameraTarget").transform;
        anchor.SetParent(transform, false);
        GameObject rig = new GameObject("PlayerThirdPersonCamera");
        rig.SetActive(false);
        rig.transform.SetParent(transform, false);
        freeLook = rig.AddComponent<CinemachineFreeLook>();
        freeLook.Priority = 20;
        freeLook.m_BindingMode = CinemachineTransposer.BindingMode.WorldSpace;
        freeLook.m_XAxis.m_InputAxisName = string.Empty;
        freeLook.m_YAxis.m_InputAxisName = string.Empty;
        freeLook.m_XAxis.m_MaxSpeed = 0;
        freeLook.m_YAxis.m_MaxSpeed = 0;
        freeLook.m_RecenterToTargetHeading.m_enabled = false;
        freeLook.m_YAxisRecentering.m_enabled = false;
        freeLook.m_Lens.FieldOfView = 55;
        freeLook.m_Lens.NearClipPlane = 0.1f;
        for (int i = 0; i < 3; i++)
        {
            CinemachineVirtualCamera child = freeLook.GetRig(i);
            CinemachineOrbitalTransposer body = child.GetCinemachineComponent<CinemachineOrbitalTransposer>();
            body.m_XDamping = body.m_YDamping = body.m_ZDamping = 0.15f;
            CinemachineComposer aim = child.GetCinemachineComponent<CinemachineComposer>();
            aim.m_HorizontalDamping = aim.m_VerticalDamping = 0;
            aim.m_ScreenY = 0.5f;
        }
        CinemachineCollider collision = rig.AddComponent<CinemachineCollider>();
        collision.m_CollideAgainst = obstacleLayers;
        collision.m_IgnoreTag = "Player";
        collision.m_Strategy = CinemachineCollider.ResolutionStrategy.PullCameraForward;
        collision.m_CameraRadius = 0.25f;
        collision.m_MinimumDistanceFromTarget = 0.35f;
        collision.m_DampingWhenOccluded = 0;
        collision.m_Damping = 0.3f;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            if (freeLook != null && freeLook.gameObject.activeSelf) Unbind();
            return;
        }
        anchor.position = target.position + Vector3.up * height;
        PlayerInputController input = PlayerInputController.Instance;
        if (input == null || !input.CanLook) return;
        Vector2 look = input.LookInput;
        // 鼠标增量已表示本帧位移，无需再乘以帧间隔。
        freeLook.m_XAxis.Value = Mathf.Repeat(freeLook.m_XAxis.Value + look.x * mouseSensitivity + 180, 360) - 180;
        freeLook.m_YAxis.Value = Mathf.Clamp01(freeLook.m_YAxis.Value - look.y * verticalSensitivity);
        if (input.ZoomInput != 0)
        {
            distance = Mathf.Clamp(distance - input.ZoomInput / 120f * 0.7f, minimumDistance, maximumDistance);
            ApplyDistance();
        }
    }

    private void ApplyDistance()
    {
        freeLook.m_Orbits[0] = new CinemachineFreeLook.Orbit(distance * 0.8f, distance * 0.65f);
        freeLook.m_Orbits[1] = new CinemachineFreeLook.Orbit(distance * 0.18f, distance);
        freeLook.m_Orbits[2] = new CinemachineFreeLook.Orbit(-distance * 0.35f, distance * 0.8f);
    }

    public void Unbind()
    {
        target = null;
        if (freeLook != null)
        {
            freeLook.gameObject.SetActive(false);
            freeLook.Follow = null;
            freeLook.LookAt = null;
        }
    }
}
