using System.Collections.Generic;
using UnityEngine;

// Liga o movimento do jogador ao Animator do modelo (andar, pular, atacar).
// Os nomes dos parâmetros precisam bater com os do seu Animator Controller.
// Parâmetro que não existir no controller é simplesmente ignorado.
[RequireComponent(typeof(CharacterController))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] Animator animator;          // o Animator do MODELO (filho do Player)
    [SerializeField] float maxSpeed = 7f;        // igual ao Max Speed do PlayerMotor
    [SerializeField] bool normalizeSpeed = true; // true: Speed vai de 0 a 1 | false: metros por segundo
    [SerializeField] float damping = 0.1f;

    [Header("Nomes dos parâmetros do Animator")]
    [SerializeField] string speedParam = "Speed";        // Float
    [SerializeField] string groundedParam = "Grounded";  // Bool
    [SerializeField] string jumpParam = "Jump";          // Trigger
    [SerializeField] string attackParam = "Attack";      // Trigger

    readonly Dictionary<string, AnimatorControllerParameterType> parameters =
        new Dictionary<string, AnimatorControllerParameterType>();
    CharacterController cc;
    bool wasGrounded = true;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogError("PlayerAnimator: não achei nenhum Animator. Arraste o do modelo no campo Animator.");
            enabled = false;
            return;
        }

        animator.applyRootMotion = false; // quem move o personagem é o CharacterController
        foreach (var p in animator.parameters) parameters[p.name] = p.type;
    }

    void Update()
    {
        Vector3 flat = cc.velocity;
        flat.y = 0f;
        float speed = normalizeSpeed ? flat.magnitude / Mathf.Max(0.01f, maxSpeed) : flat.magnitude;

        if (Has(speedParam, AnimatorControllerParameterType.Float))
            animator.SetFloat(speedParam, speed, damping, Time.deltaTime);

        bool grounded = cc.isGrounded;
        if (Has(groundedParam, AnimatorControllerParameterType.Bool))
            animator.SetBool(groundedParam, grounded);

        if (wasGrounded && !grounded && cc.velocity.y > 1f &&
            Has(jumpParam, AnimatorControllerParameterType.Trigger))
            animator.SetTrigger(jumpParam);

        wasGrounded = grounded;
    }

    public void TriggerAttack()
    {
        if (animator != null && Has(attackParam, AnimatorControllerParameterType.Trigger))
            animator.SetTrigger(attackParam);
    }

    bool Has(string name, AnimatorControllerParameterType type)
    {
        return !string.IsNullOrEmpty(name) && parameters.TryGetValue(name, out var t) && t == type;
    }
}
