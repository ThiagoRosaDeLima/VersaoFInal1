using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
public class PlayerMotor : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] float maxSpeed = 7f;
    [SerializeField] float acceleration = 50f;
    [SerializeField] float deceleration = 60f;
    [SerializeField, Range(0f, 1f)] float airControl = 0.6f;
    [SerializeField] float turnSpeed = 720f;

    [Header("Pulo")]
    [SerializeField] float jumpHeight = 1.6f;
    [SerializeField] float gravity = -30f;
    [SerializeField] float coyoteTime = 0.12f;
    [SerializeField] float jumpBufferTime = 0.12f;

    [Header("Knockback")]
    [SerializeField] float externalDrag = 20f;

    CharacterController cc;
    Transform cam;
    Vector2 moveInput;
    Vector3 horizontalVelocity;
    Vector3 externalVelocity;
    float verticalVelocity;
    float lastGroundedTime = -999f;
    float lastJumpPressedTime = -999f;

    public bool CanMove { get; set; } = true;

    // O jogador só se mexe quando a partida está no estado Playing
    bool IsGameActive =>
        GameManager.Instance == null ||
        GameManager.Instance.Current == GameManager.State.Playing;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        var pi = GetComponent<PlayerInput>();
        cam = pi.camera != null
            ? pi.camera.transform
            : (Camera.main != null ? Camera.main.transform : transform);
    }

    // PlayerInput em modo "Send Messages"
    void OnMove(InputValue v) => moveInput = v.Get<Vector2>();

    void OnJump(InputValue v)
    {
        if (v.isPressed) lastJumpPressedTime = Time.time;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        bool active = CanMove && IsGameActive;
        bool grounded = cc.isGrounded;

        if (grounded)
        {
            lastGroundedTime = Time.time;
            if (verticalVelocity < 0f) verticalVelocity = -2f; // mantém colado no chão
        }

        // Direção relativa à câmera do próprio jogador
        Vector3 fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 wish = active
            ? Vector3.ClampMagnitude(fwd * moveInput.y + right * moveInput.x, 1f)
            : Vector3.zero;

        float rate = wish.sqrMagnitude > 0.01f ? acceleration : deceleration;
        if (!grounded) rate *= airControl;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, wish * maxSpeed, rate * dt);

        // Pulo com coyote time + buffer
        bool canJump = active && Time.time - lastGroundedTime <= coyoteTime;
        bool buffered = Time.time - lastJumpPressedTime <= jumpBufferTime;
        if (canJump && buffered)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            lastGroundedTime = -999f;
            lastJumpPressedTime = -999f;
        }
        verticalVelocity += gravity * dt;

        externalVelocity = Vector3.MoveTowards(externalVelocity, Vector3.zero, externalDrag * dt);

        Vector3 velocity = horizontalVelocity + externalVelocity + Vector3.up * verticalVelocity;
        cc.Move(velocity * dt);

        if (horizontalVelocity.sqrMagnitude > 0.1f)
        {
            Quaternion target = Quaternion.LookRotation(horizontalVelocity);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * dt);
        }
    }

    /// Para explosões, golpes e atropelamentos.
    public void AddImpulse(Vector3 impulse)
    {
        externalVelocity += new Vector3(impulse.x, 0f, impulse.z);
        if (impulse.y > 0f) verticalVelocity = impulse.y;
    }
}