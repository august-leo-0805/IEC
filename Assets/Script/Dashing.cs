using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dashing : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform playerCam;
    private Rigidbody rb;
    private PlayerMovement pm;

    [Header("Dashing")]
    public float dashForce;
    public float dashDuration;

    [Header("Dash Limits")]
    public int maxDashes = 1;
    private int dashesLeft;

    [Header("CameraEffects")]
    public PlayerCam cam;
    public float dashFov;

    [Header("Settings")]
    public bool useCameraForward = true;
    public bool allowAllDirections = true;
    public bool disableGravity = false;
    public bool resetVel = true;

    [Header("Momentum Settings")]
    [Range(0f, 1f)]
    [Tooltip("공중 대시 시 기존 관성을 얼마나 유지할지 설정합니다. (0 = 완전정지, 1 = 100% 유지)")]
    public float momentumRetention = 0.2f; // 기본값: 기존 속도의 20%만 유지

    [Header("Cooldown")]
    public float dashCd;
    private float dashCdTimer;

    [Header("Input")]
    public KeyCode dashKey = KeyCode.E;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<PlayerMovement>();
        dashesLeft = maxDashes;
    }

    private void Update()
    {
        if (pm != null && pm.isTransitioning) return;

        // 남은 대시 횟수가 있을 때만 발동
        if (Input.GetKeyDown(dashKey) && dashesLeft > 0 && dashCdTimer <= 0)
            Dash();

        if (dashCdTimer > 0)
            dashCdTimer -= Time.deltaTime;
    }

    private void Dash()
    {
        if (dashCdTimer > 0) return;
        else dashCdTimer = dashCd;

        dashesLeft--; // 대시 사용 시 횟수 차감
        pm.dashing = true;

   
        if (pm.activeGrapple || pm.grappling)
        {
            pm.activeGrapple = false;
            GetComponent<Grappling>().StopGrapple();
        }

        pm.isDroppingFromGrapple = false;

        cam.DoFov(dashFov);

        Transform forwardT;

        if (useCameraForward)
            forwardT = playerCam;
        else
            forwardT = orientation;

        Vector3 direction = GetDirection(forwardT);
        Vector3 forceToApply = direction * dashForce;

        if (disableGravity)
            pm.isGraviting = false;

        delayedForceToApply = forceToApply;
        Invoke(nameof(DelayedDashForce), 0.025f);
        Invoke(nameof(ResetDash), dashDuration);
    }

    private Vector3 delayedForceToApply;
    private void DelayedDashForce()
    {
        if (pm.state == PlayerMovement.MovementState.air || pm.state == PlayerMovement.MovementState.grappling)
        {
            // 공중이거나 그래플링 중일 때는 인스펙터에서 설정한 배율만큼만 속도를 남깁니다.
            rb.linearVelocity = rb.linearVelocity * momentumRetention;
        }
        else if (resetVel)
        {
            // 땅에 있을 때는 기존처럼 속도를 완전히 0으로 만들고 깔끔하게 대시합니다.
            rb.linearVelocity = Vector3.zero;
        }

        rb.AddForce(delayedForceToApply, ForceMode.Impulse);
    }

    private void ResetDash()
    {
        pm.dashing = false;
        cam.DoFov(80f);

        if (disableGravity)
            pm.isGraviting = true;
    }

    private Vector3 GetDirection(Transform forwardT)
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 forwardOnWall = Vector3.ProjectOnPlane(forwardT.forward, pm.currentGravity).normalized;
        Vector3 rightOnWall = Vector3.ProjectOnPlane(forwardT.right, pm.currentGravity).normalized;

        Vector3 direction = new Vector3();

        if (allowAllDirections)
            direction = (forwardOnWall * verticalInput) + (rightOnWall * horizontalInput);
        else
            direction = forwardOnWall;

        if (verticalInput == 0 && horizontalInput == 0)
            direction = forwardOnWall;

    // 중력이 아래일 때만 월드 Y를 지운다. 벽/천장 중력에서는 이미 평면 투영된 방향을 그대로 쓴다.
    if (pm.currentGravity == Vector3.down)
        direction.y = 0;
    else
        direction = Vector3.ProjectOnPlane(direction, pm.currentGravity);

            return direction.normalized;
        }

// 외부에서 대시 횟수를 다시 채워줄 때 호출하는 함수
public void ResetDashCount()
        {
            dashesLeft = maxDashes;
        }

}

// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class Dashing : MonoBehaviour
// {
//     [Header("References")]
//     public Transform orientation;
//     public Transform playerCam;
//     private Rigidbody rb;
//     private PlayerMovement pm;

//     [Header("Dashing")]
//     public float dashForce;
//     public float dashDuration;

//     [Header("Dash Limits")]
//     public int maxDashes = 1; // 🌟 최대 연속 대시 횟수
//     private int dashesLeft;

//     [Header("CameraEffects")]
//     public PlayerCam cam;
//     public float dashFov;

//     [Header("Settings")]
//     public bool useCameraForward = true;
//     public bool allowAllDirections = true;
//     public bool disableGravity = false;
//     public bool resetVel = true;

//     [Header("Cooldown")]
//     public float dashCd;
//     private float dashCdTimer;

//     [Header("Input")]
//     public KeyCode dashKey = KeyCode.E;

//     private void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//         pm = GetComponent<PlayerMovement>();
//         dashesLeft = maxDashes; // 초기화
//     }

//     private void Update()
//     {
//         if (pm != null && pm.isTransitioning) return;

//         // 🌟 남은 대시 횟수가 있을 때만 발동
//         if (Input.GetKeyDown(dashKey) && dashesLeft > 0 && dashCdTimer <= 0)
//             Dash();

//         if (dashCdTimer > 0)
//             dashCdTimer -= Time.deltaTime;
//     }

//     // private void Dash()
//     // {
//     //     if (dashCdTimer > 0) return;
//     //     else dashCdTimer = dashCd;

//     //     pm.dashing = true;

//     //     cam.DoFov(dashFov);

//     //     Transform forwardT;

//     //     if (useCameraForward)
//     //         forwardT = playerCam; /// where you're looking
//     //     else
//     //         forwardT = orientation; /// where you're facing (no up or down)

//     //     Vector3 direction = GetDirection(forwardT);

//     //     Vector3 forceToApply = direction * dashForce;

//     //     if (disableGravity)
//     //         pm.isGraviting = false;

//     //     delayedForceToApply = forceToApply;
//     //     Invoke(nameof(DelayedDashForce), 0.025f);

//     //     Invoke(nameof(ResetDash), dashDuration);
//     // }

//     private void Dash()
//     {
//         if (dashCdTimer > 0) return;
//         else dashCdTimer = dashCd;

//         dashesLeft--; // 🌟 대시 사용 시 횟수 차감
//         pm.dashing = true;

//         // 대시 중에는 그래플 낙하 감속을 꺼줍니다.
//         pm.isDroppingFromGrapple = false; 

//         cam.DoFov(dashFov);

//         Transform forwardT;

//         if (useCameraForward)
//             forwardT = playerCam; 
//         else
//             forwardT = orientation; 

//         // 2. 방향 계산
//         Vector3 direction = GetDirection(forwardT);
//         Vector3 forceToApply = direction * dashForce;

//         if (disableGravity)
//             pm.isGraviting = false; // pm의 중력 변수명 오타 주의 (isGraviting -> isGravity 등 확인 필요)

//         delayedForceToApply = forceToApply;
//         Invoke(nameof(DelayedDashForce), 0.025f);
//         Invoke(nameof(ResetDash), dashDuration);
//     }

//     private Vector3 delayedForceToApply;
//     private void DelayedDashForce()
//     {
//         if (resetVel)
//             rb.linearVelocity = Vector3.zero;

//         rb.AddForce(delayedForceToApply, ForceMode.Impulse);
//     }

//     private void ResetDash()
//     {
//         pm.dashing = false;
//         cam.DoFov(80f);

//         if (disableGravity)
//             pm.isGraviting = true;
//     }

//     // private Vector3 GetDirection(Transform forwardT)
//     // {
//     //     float horizontalInput = Input.GetAxisRaw("Horizontal");
//     //     float verticalInput = Input.GetAxisRaw("Vertical");

//     //     Vector3 direction = new Vector3();

//     //     if (allowAllDirections)
//     //         direction = forwardT.forward * verticalInput + forwardT.right * horizontalInput;
//     //     else
//     //         direction = forwardT.forward;

//     //     if (verticalInput == 0 && horizontalInput == 0)
//     //         direction = forwardT.forward;

//     //     return direction.normalized;
//     // }

//     private Vector3 GetDirection(Transform forwardT)
//     {
//         float horizontalInput = Input.GetAxisRaw("Horizontal");
//         float verticalInput = Input.GetAxisRaw("Vertical");

//         Vector3 forwardOnWall = Vector3.ProjectOnPlane(forwardT.forward, pm.currentGravity).normalized;
//         Vector3 rightOnWall = Vector3.ProjectOnPlane(forwardT.right, pm.currentGravity).normalized;

//         Vector3 direction = new Vector3();

//         if (allowAllDirections)
//             direction = (forwardOnWall * verticalInput) + (rightOnWall * horizontalInput);
//         else
//             direction = forwardOnWall;

//         if (verticalInput == 0 && horizontalInput == 0)
//             direction = forwardOnWall;

//         direction.y = 0;
//         return direction.normalized;
//     }

//     // 🌟 외부에서 대시 횟수를 다시 채워줄 때 호출하는 함수
//     public void ResetDashCount()
//     {
//         dashesLeft = maxDashes;
//     }
// }

