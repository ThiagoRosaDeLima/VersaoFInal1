using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Health))]
public class StoryCharacter : MonoBehaviour, IInteractable
{
    public enum Role { Protagonist, Wife, Friend }

    public static readonly List<StoryCharacter> All = new List<StoryCharacter>();

    [SerializeField] Role role = Role.Wife;
    [SerializeField] float rescueSeconds = 3f;

    public Role CharacterRole => role;
    public Health Life { get; private set; }
    public bool IsPlayer { get; private set; }
    public bool Eliminated { get; private set; }   // foi derrotado pelo menos uma vez
    public bool HasRescuer { get; private set; }   // a esposa já foi salva ou levada
    public Role Rescuer { get; private set; }      // papel de quem ficou com a esposa

    void Awake()
    {
        Life = GetComponent<Health>();
        IsPlayer = TryGetComponent<PlayerInput>(out _);
    }

    void OnEnable()
    {
        All.Add(this);
        Life.OnDied += HandleDied;
    }

    void OnDisable()
    {
        All.Remove(this);
        if (Life != null) Life.OnDied -= HandleDied;
    }

    void HandleDied(Health _)
    {
        Eliminated = true;
    }

    // Usado pelo EndingManager para dar o papel aos jogadores
    public void Setup(Role newRole)
    {
        role = newRole;
    }

    static Role RoleOf(GameObject player)
    {
        return player.TryGetComponent(out StoryCharacter story) ? story.CharacterRole : Role.Protagonist;
    }

    // --- IInteractable (só a esposa pode ser salva ou levada) ---
    public float HoldSeconds => rescueSeconds;

    public bool CanInteract(GameObject player)
    {
        if (role != Role.Wife || HasRescuer || Life.IsDead) return false;
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return false;
        return RoleOf(player) != Role.Wife;
    }

    public string GetPrompt(GameObject player)
    {
        return RoleOf(player) == Role.Friend
            ? "Segure o botão de interagir para fugir com a esposa"
            : "Segure o botão de interagir para salvar a esposa";
    }

    public void Interact(GameObject player)
    {
        if (!CanInteract(player)) return;
        Rescuer = RoleOf(player);
        HasRescuer = true;
    }
}