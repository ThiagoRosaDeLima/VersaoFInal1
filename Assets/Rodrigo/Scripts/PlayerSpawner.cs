using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] GameObject playerPrefab;
    [SerializeField] Transform[] spawnPoints;

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStarted += SpawnPlayers;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStarted -= SpawnPlayers;
    }

    void SpawnPlayers(int count)
    {
        if (playerPrefab == null)
        {
            Debug.LogError("PlayerSpawner: arraste o prefab Player no campo Player Prefab.");
            return;
        }

        for (int i = 0; i < count && i < GameSession.Count; i++)
        {
            var slot = GameSession.Players[i];
            var player = PlayerInput.Instantiate(playerPrefab, playerIndex: i, controlScheme: slot.scheme,
                                                 splitScreenIndex: -1, pairWithDevices: slot.devices);
            if (player == null)
            {
                Debug.LogError("PlayerSpawner: não foi possível criar o jogador " + (i + 1) + ".");
                continue;
            }
            Place(player, i);
        }
    }

    void Place(PlayerInput player, int index)
    {
        Transform point = (spawnPoints != null && spawnPoints.Length > 0)
            ? spawnPoints[Mathf.Min(index, spawnPoints.Length - 1)]
            : transform;

        var cc = player.GetComponent<CharacterController>();
        cc.enabled = false;   // o CharacterController ignora mudanças de posição enquanto ligado
        player.transform.SetPositionAndRotation(point.position, Quaternion.Euler(0f, point.eulerAngles.y, 0f));
        cc.enabled = true;

        if (player.TryGetComponent(out PlayerLook look)) look.SetYaw(point.eulerAngles.y);
        player.SendMessage("SetSpawnPosition", point.position, SendMessageOptions.DontRequireReceiver);
    }
}