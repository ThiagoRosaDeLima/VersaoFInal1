using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health), typeof(PlayerMotor), typeof(CharacterController))]
public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] float respawnDelay = 3f;

    public Vector3 SpawnPosition { get; private set; }
    public float TimeUntilRespawn { get; private set; }

    Health health;
    PlayerMotor motor;
    CharacterController cc;

    void Awake()
    {
        health = GetComponent<Health>();
        motor = GetComponent<PlayerMotor>();
        cc = GetComponent<CharacterController>();
        SpawnPosition = transform.position;
        health.OnDied += HandleDied;
    }

    void OnDestroy()
    {
        if (health != null) health.OnDied -= HandleDied;
    }

    // Chamado pelo PlayerSpawner (via SendMessage) quando o jogador nasce
    void SetSpawnPosition(Vector3 position)
    {
        SpawnPosition = position;
    }

    void HandleDied(Health _)
    {
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        motor.CanMove = false;
        TimeUntilRespawn = respawnDelay;
        while (TimeUntilRespawn > 0f)
        {
            TimeUntilRespawn -= Time.deltaTime;
            yield return null;
        }

        cc.enabled = false;
        transform.position = SpawnPosition;
        cc.enabled = true;

        health.ResetHealth();
        motor.CanMove = true;
    }
}