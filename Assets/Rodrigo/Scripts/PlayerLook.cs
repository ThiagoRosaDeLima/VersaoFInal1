using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerLook : MonoBehaviour
{
    [Header("Sensibilidade")]
    [SerializeField] float mouseSensitivity = 0.1f;   // graus por pixel
    [SerializeField] float stickSensitivity = 150f;   // graus por segundo
    [SerializeField] bool invertY = false;

    [Header("Limites verticais")]
    [SerializeField] float minPitch = -25f;  // câmera abaixo (olhando pra cima)
    [SerializeField] float maxPitch = 60f;   // câmera acima (olhando pra baixo)

    public float Yaw { get; private set; }
    public float Pitch { get; private set; } = 15f;

    PlayerInput pi;
    Vector2 stickInput;

    void Awake()
    {
        pi = GetComponent<PlayerInput>();
        Yaw = transform.eulerAngles.y;
    }

    public void SetYaw(float yaw)
    {
        Yaw = yaw;
    }

    void OnLook(InputValue v)
    {
        Vector2 input = v.Get<Vector2>();
        if (pi == null) pi = GetComponent<PlayerInput>();   // a mensagem pode chegar antes do Awake
        bool gamepad = pi.devices.Count > 0 && pi.devices[0] is Gamepad;

        if (gamepad)
            stickInput = input;                                                // aplicado a cada frame no Update
        else
            ApplyLook(input * mouseSensitivity * GameSettings.Sensitivity);    // delta do mouse já é por frame
    }

    void Update()
    {
        if (stickInput.sqrMagnitude > 0f)
            ApplyLook(stickInput * stickSensitivity * GameSettings.Sensitivity * Time.deltaTime);
    }

    void ApplyLook(Vector2 delta)
    {
        Yaw += delta.x;
        Pitch += invertY ? delta.y : -delta.y;
        Pitch = Mathf.Clamp(Pitch, minPitch, maxPitch);
    }
}