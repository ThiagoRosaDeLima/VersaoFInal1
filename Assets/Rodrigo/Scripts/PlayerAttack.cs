using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerLook), typeof(Health), typeof(CharacterController))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Soco")]
    [SerializeField] float damage = 20f;
    [SerializeField] float reach = 1.6f;       // distância da área do golpe à frente do jogador
    [SerializeField] float radius = 1.1f;      // tamanho da área do golpe
    [SerializeField] float knockback = 14f;
    [SerializeField] float cooldown = 0.45f;
    [SerializeField] bool friendlyFire = true; // um jogador pode bater no outro
    [SerializeField] LayerMask hitMask = ~0;

    [Header("Efeito")]
    [SerializeField] bool showSwingEffect = true;

    PlayerLook look;
    Health ownHealth;
    CharacterController cc;
    float nextAttackTime;
    readonly HashSet<Health> hitThisSwing = new HashSet<Health>();

    void Awake()
    {
        look = GetComponent<PlayerLook>();
        ownHealth = GetComponent<Health>();
        cc = GetComponent<CharacterController>();
    }

    // Ação "Attack" do Input Actions (PlayerInput em modo Send Messages)
    void OnAttack(InputValue value)
    {
        if (value.isPressed) TryAttack();
    }

    void TryAttack()
    {
        if (Time.time < nextAttackTime || ownHealth.IsDead) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        nextAttackTime = Time.time + cooldown;

        // Vira para onde a câmera olha
        transform.rotation = Quaternion.Euler(0f, look.Yaw, 0f);

        Vector3 center = cc.bounds.center + transform.forward * reach;
        hitThisSwing.Clear();

        foreach (var col in Physics.OverlapSphere(center, radius, hitMask, QueryTriggerInteraction.Ignore))
        {
            var target = col.GetComponentInParent<Health>();
            if (target == null || target == ownHealth || target.IsDead) continue;
            if (!hitThisSwing.Add(target)) continue;
            if (!friendlyFire && target.GetComponent<PlayerMotor>() != null) continue;

            Vector3 dir = target.transform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) dir = transform.forward;

            target.TakeDamage(damage, dir, knockback);
        }

        if (showSwingEffect) SwingEffect(center);
    }

    // Bolinha amarela rápida, só para o golpe ser visível até termos animação
    void SwingEffect(Vector3 center)
    {
        var fx = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(fx.GetComponent<Collider>());
        fx.transform.position = center;
        fx.transform.localScale = Vector3.one * (radius * 1.6f);
        fx.GetComponent<Renderer>().material.color = new Color(1f, 0.9f, 0.2f);
        Destroy(fx, 0.08f);
    }
}