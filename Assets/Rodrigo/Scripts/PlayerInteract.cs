using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput), typeof(CharacterController), typeof(Health))]
public class PlayerInteract : MonoBehaviour
{
    [SerializeField] float range = 2.4f;
    [SerializeField] LayerMask mask = ~0;

    public string Prompt { get; private set; } = "";
    public float Progress { get; private set; }   // 0 a 1 enquanto o botão está sendo segurado

    readonly Collider[] buffer = new Collider[16];
    PlayerInput pi;
    CharacterController cc;
    Health health;
    InputAction interact;
    float held;

    void Awake()
    {
        pi = GetComponent<PlayerInput>();
        cc = GetComponent<CharacterController>();
        health = GetComponent<Health>();
    }

    void Start()
    {
        interact = pi.actions.FindAction("Interact");
        if (interact == null)
            Debug.LogWarning("PlayerInteract: não achei a ação Interact no Input Actions.");
    }

    void Update()
    {
        IInteractable target = null;
        if (!health.IsDead && GameManager.Instance != null && GameManager.Instance.IsPlaying)
            target = FindNearest();

        if (target == null)
        {
            Prompt = "";
            Progress = 0f;
            held = 0f;
            return;
        }

        Prompt = target.GetPrompt(gameObject);

        if (interact == null || !interact.IsPressed())
        {
            held = 0f;
            Progress = 0f;
            return;
        }

        held += Time.deltaTime;
        Progress = Mathf.Clamp01(held / Mathf.Max(0.01f, target.HoldSeconds));

        if (held >= target.HoldSeconds)
        {
            held = 0f;
            Progress = 0f;
            target.Interact(gameObject);
        }
    }

    IInteractable FindNearest()
    {
        int count = Physics.OverlapSphereNonAlloc(cc.bounds.center, range, buffer, mask, QueryTriggerInteraction.Ignore);
        IInteractable best = null;
        float bestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            var candidate = buffer[i].GetComponentInParent<IInteractable>();
            if (candidate == null || !candidate.CanInteract(gameObject)) continue;

            float distance = (buffer[i].transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = candidate;
            }
        }
        return best;
    }
}